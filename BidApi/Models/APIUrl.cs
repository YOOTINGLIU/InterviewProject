using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BidApi.Models
{
    public class APIUrl
    {
        public string GetFileSttingStr(string host)
        {
            List<SettingName> settingNames = new List<SettingName> {
            new SettingName{KeyWord="localhost",SettingKeyName="localhostFiles"},
            new SettingName{KeyWord="dtz",SettingKeyName="DtzBidFiles"},
            new SettingName{KeyWord="spz",SettingKeyName="SpzBidFiles"},
            new SettingName{KeyWord="dev",SettingKeyName="DevBidFiles"},
            };
            var matchedSetting = settingNames.FirstOrDefault(setting => host.Contains(setting.KeyWord))?.SettingKeyName ?? "BidFiles";
            return matchedSetting;
        }
        public class SettingName
        {
            public string KeyWord { set; get; }
            public string SettingKeyName { set; get; }

        }

    }
}