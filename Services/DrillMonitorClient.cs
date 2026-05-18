using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Web.Script.Serialization;
using BCS_Loader.Models;

namespace BCS_Loader.Services
{
    class DrillMonitorClient
    {
        private readonly string _baseUrl;
        private readonly int    _timeoutMs;

        public DrillMonitorClient(string ip, int port, int timeoutMs = 5000)
        {
            _baseUrl   = string.Format("http://{0}:{1}", ip, port);
            _timeoutMs = timeoutMs;
        }

        public string GetVersion()
        {
            var json = Get("/api/health");
            var vi   = json.IndexOf("\"version\":\"");
            if (vi < 0) return null;
            var vs = vi + 11;
            var ve = json.IndexOf('"', vs);
            return ve > vs ? json.Substring(vs, ve - vs) : null;
        }

        public List<IndicatorInfo> GetActiveIndicators()
        {
            var json = Get("/api/indicators/active");
            return ParseIndicators(json);
        }

        private string Get(string path)
        {
            var req = (HttpWebRequest)WebRequest.Create(_baseUrl + path);
            req.Timeout = _timeoutMs;
            req.Method  = "GET";
            using (var resp = (HttpWebResponse)req.GetResponse())
            using (var sr   = new StreamReader(resp.GetResponseStream()))
                return sr.ReadToEnd();
        }

        private static List<IndicatorInfo> ParseIndicators(string json)
        {
            var list = new List<IndicatorInfo>();
            if (string.IsNullOrEmpty(json)) return list;

            var js  = new JavaScriptSerializer();
            var arr = js.Deserialize<object>(json) as IList;
            if (arr == null) return list;

            foreach (var item in arr)
            {
                var obj = item as Dictionary<string, object>;
                if (obj == null) continue;
                var id   = obj.ContainsKey("id") ? Convert.ToInt32(obj["id"]) : 0;
                var text = obj.ContainsKey("header_text") && obj["header_text"] != null
                    ? obj["header_text"].ToString() : "";
                if (id > 0)
                    list.Add(new IndicatorInfo { Id = id, HeaderText = text });
            }
            return list;
        }
    }
}
