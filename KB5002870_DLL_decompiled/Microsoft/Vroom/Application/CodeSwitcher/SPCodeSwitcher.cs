using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint.Flighting;
using Microsoft.Vroom.Helpers;

namespace Microsoft.Vroom.Application.CodeSwitcher;

[ServiceImplementation(typeof(ICodeSwitcher))]
internal class SPCodeSwitcher : ICodeSwitcher
{
	private static readonly ConcurrentDictionary<string, Guid> CodeSwitcherCachedGuids = new ConcurrentDictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);

	private readonly IFeatureHelper featureHelper;

	public SPCodeSwitcher(IFeatureHelper featureHelper)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)featureHelper, "featureHelper");
		this.featureHelper = featureHelper;
	}

	public IDictionary<string, bool> GetFeatureStatus(HashSet<string> requestedFeatures)
	{
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		foreach (string requestedFeature in requestedFeatures)
		{
			if (!string.IsNullOrEmpty(requestedFeature))
			{
				bool? flag = null;
				long result2;
				ExpFeatureId result3;
				if (((requestedFeature.Length == 33) & (requestedFeature[0] == 'k')) && Guid.TryParse(requestedFeature.Substring(1), out var result))
				{
					flag = featureHelper.IsKilled(result, "00000000", result.ToString("n"));
				}
				else if (requestedFeature.Length > 1 && requestedFeature[0] == 'f' && requestedFeature[1] >= '0' && requestedFeature[1] <= '9' && long.TryParse(requestedFeature.Substring(1), out result2))
				{
					flag = featureHelper.IsEnabled((ExpFeatureId)result2);
				}
				else if (Enum.TryParse<ExpFeatureId>(requestedFeature, out result3))
				{
					flag = featureHelper.IsEnabled(result3);
				}
				if (flag.HasValue)
				{
					dictionary[requestedFeature] = flag == true;
				}
			}
		}
		return dictionary;
	}

	public bool IsEnabled(string key, string dateCreated)
	{
		Guid orAdd = CodeSwitcherCachedGuids.GetOrAdd(key, delegate(string killswitchName)
		{
			using MD5 mD = MD5.Create();
			byte[] b = mD.ComputeHash(Encoding.UTF8.GetBytes(killswitchName.ToLowerInvariant()));
			return new Guid(b);
		});
		return !featureHelper.IsKilled(orAdd, dateCreated, key);
	}
}
