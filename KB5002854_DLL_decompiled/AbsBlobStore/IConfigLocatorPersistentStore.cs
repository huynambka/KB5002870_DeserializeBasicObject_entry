using System;
using System.Text.RegularExpressions;

namespace AbsBlobStore;

public interface IConfigLocatorPersistentStore<T> where T : AbsConfig, new()
{
	string ConfigLocatorKeyPrefix { get; }

	bool StoreConfigLocator(string containerPoolKey, string serializedConfigLocator);

	string GetStoredConfigLocator(string containerPoolKey);

	bool RemoveStoredConfigLocator(string containerPoolKey);

	bool RemoveAllStoredConfigLocators(Regex configKeyRegex);

	T CreateConfig(string containerName, DateTime monthStart);

	AbsContainerPoolPair CreateConfigContainerPools(string primaryContainerName, string drContainerName, DateTime monthStart);
}
