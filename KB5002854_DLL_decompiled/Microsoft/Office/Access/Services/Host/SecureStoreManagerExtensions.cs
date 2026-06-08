using System.Collections.Generic;
using Microsoft.Office.Access.Services.Database;

namespace Microsoft.Office.Access.Services.Host;

internal static class SecureStoreManagerExtensions
{
	internal static Dictionary<string, LoginConfiguration> GetLoginIfExists(this ISecureStoreManager secureStore, params string[] keys)
	{
		Dictionary<string, LoginConfiguration> dictionary = new Dictionary<string, LoginConfiguration>();
		foreach (string text in keys)
		{
			if (secureStore.TryGetLogin(text, out var loginConfiguration))
			{
				dictionary.Add(text, loginConfiguration);
			}
		}
		return dictionary;
	}

	internal static void DeleteLoginIfExists(this ISecureStoreManager secureStore, params string[] keys)
	{
		foreach (string loginTargetApplicationId in keys)
		{
			if (secureStore.LoginExists(loginTargetApplicationId))
			{
				secureStore.DeleteLogin(loginTargetApplicationId);
			}
		}
	}
}
