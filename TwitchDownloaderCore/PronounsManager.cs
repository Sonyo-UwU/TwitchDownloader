using TwitchDownloaderCore.TwitchObjects;

namespace TwitchDownloaderCore
{
    public sealed class PronounsManager
    {
        private readonly Dictionary<string, string> _cache = [];
        private Dictionary<string, Pronoun> _pronouns = null;

        public string GetPronouns(string login)
        {
            if (_cache.TryGetValue(login, out var pronounsString))
            {
                return pronounsString;
            }

            return "";
        }

        public async Task FetchPronouns(IEnumerable<string> logins)
        {
            foreach (var chunk in logins.Distinct().Where(l => l is not null && !_cache.ContainsKey(l)).Chunk(10))
            {
                foreach (var (login, pronouns) in await Task.WhenAll(chunk.Select(async l => (l, await TwitchHelper.GetUserPronouns(l)))))
                {
                    var value = await formatPronouns(pronouns);
                    _cache[login] = value;
                }
            }
        }

        public async Task<string> GetPronounsAsync(string login)
        {
            if (_cache.TryGetValue(login, out var pronounsString))
            {
                return pronounsString;
            }

            var pronouns = await TwitchHelper.GetUserPronouns(login);
            var value = await formatPronouns(pronouns);
            return _cache[login] = value;
        }

        private async Task<string> formatPronouns(UserPronouns pronouns)
        {
            if (pronouns is null)
                return "";

            _pronouns ??= await TwitchHelper.GetAllPronouns();

            var pronoun = _pronouns[pronouns.pronoun_id];
            var first = pronoun.subject;
            var second = pronouns.alt_pronoun_id is not null ? _pronouns[pronouns.alt_pronoun_id].subject : (pronoun.singular ? null : pronoun.@object);
            return second is not null ? $"{first}/{second}" : first;
        }
    }
}
