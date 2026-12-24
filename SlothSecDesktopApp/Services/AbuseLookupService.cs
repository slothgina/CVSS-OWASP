using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using SlothSec.RiskCore.Models;
using SlothSec.RiskCore.Services;

namespace SlothSecDesktopApp.Services;

public class AbuseLookupService
{
    private readonly AbuseIpLookup _lookup;

    public AbuseLookupService()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>())
            .Build();

        _lookup = new AbuseIpLookup(new HttpClient(), config);
    }

    public async Task<AbuseIpResult?> LookupAsync(string ip)
    {
        if (string.IsNullOrWhiteSpace(ip))
            return null;

        return await _lookup.CheckIpAsync(ip);
    }
}
