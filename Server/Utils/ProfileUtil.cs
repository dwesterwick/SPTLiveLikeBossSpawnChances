using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Helpers.Profile;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Profile;

namespace LiveLikeBossSpawnChances.Utils
{
    [Injectable(InjectionType.Singleton)]
    public class ProfileUtil
    {
        private ProfileHelper _profileHelper;

        public ProfileUtil(ProfileHelper profileHelper)
        {
            _profileHelper = profileHelper;
        }

        public SptProfile? GetFullProfile(MongoId sessionId) => _profileHelper?.GetFullProfile(sessionId);
        public PmcData? GetPmcProfile(MongoId sessionId) => _profileHelper.GetPmcProfile(sessionId);
        public PmcData? GetScavProfile(MongoId sessionId) => _profileHelper.GetScavProfile(sessionId);

        public int? GetPmcLevel(MongoId sessionId)
        {
            PmcData? pmcData = GetPmcProfile(sessionId);
            return pmcData?.Info?.Level;
        }

        public double? GetPlayerHours(MongoId sessionId)
        {
            PmcData? pmcData = GetPmcProfile(sessionId);
            if (pmcData == null)
            {
                return null;
            }

            PmcData? scavData = GetScavProfile(sessionId);
            SptProfile? fullData = GetFullProfile(sessionId);

            // SPT 3.11 tracking method
            long pmcTotalInGameTime = pmcData?.Stats?.Eft?.TotalInGameTime ?? 0;
            long scavTotalInGameTime = scavData?.Stats?.Eft?.TotalInGameTime ?? 0;
            double totalCharacterTotalInGameTimeHours = (pmcTotalInGameTime + scavTotalInGameTime) / 3600.0;

            // SPT 4.x tracking method
            long pmcLifeTime = pmcData?.Stats?.Eft?.OverallCounters?.Items?.FirstOrDefault(counter => counter.Key?.Contains("LifeTime") == true)?.Value ?? 0;
            long scavLifeTime = scavData?.Stats?.Eft?.OverallCounters?.Items?.FirstOrDefault(counter => counter.Key?.Contains("LifeTime") == true)?.Value ?? 0;
            double totalCharacterLifeTimeHours = (pmcLifeTime + scavLifeTime) / 3600.0;

            // SPT 4.1.7 tracking method
            long inGameTime = fullData?.ProfileInfo?.TotalInGame ?? 0;
            double inGameTimeHours = inGameTime / 3600.0;

            double highestCharacterInGameTimeHours = Math.Max(totalCharacterTotalInGameTimeHours, totalCharacterLifeTimeHours);
            double highestOverallInGameTimeHours = Math.Max(highestCharacterInGameTimeHours, inGameTimeHours);

            return Math.Round(highestOverallInGameTimeHours, 2);
        }
    }
}
