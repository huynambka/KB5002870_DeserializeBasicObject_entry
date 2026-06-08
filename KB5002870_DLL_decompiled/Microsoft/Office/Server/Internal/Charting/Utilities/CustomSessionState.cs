using System.Text;
using Microsoft.Office.Server.Administration;

namespace Microsoft.Office.Server.Internal.Charting.Utilities;

internal static class CustomSessionState
{
	public const int SessionExpirationDuration = 60;

	internal static string StoreData(byte[] serializedData, int sessionExpirationDuration)
	{
		StateKey stateKey = StateKey.GenerateKey();
		StateManager.Current.CreateState(stateKey, serializedData, sessionExpirationDuration);
		return stateKey.ToString();
	}

	public static string StoreData(byte[] serializableData)
	{
		return StoreData(serializableData, 60);
	}

	public static string StoreData(string textData, int sessionExpirationDuration)
	{
		return StoreData(Encoding.Default.GetBytes(textData), sessionExpirationDuration);
	}

	public static string StoreData(string textData)
	{
		return StoreData(textData, 60);
	}

	public static byte[] FetchBinaryData(string key)
	{
		StateKey key2 = StateKey.ParseKey(key);
		return StateManager.Current.PeekState(key2);
	}

	public static string FetchStringData(string key)
	{
		return Encoding.Default.GetString(FetchBinaryData(key));
	}

	internal static void UpdateData(string key, byte[] serializedData, int sessionExpirationDuration)
	{
		StateKey key2 = StateKey.ParseKey(key);
		StateManager.Current.UpdateState(key2, serializedData, sessionExpirationDuration);
	}

	internal static void UpdateData(string key, byte[] serializedData)
	{
		UpdateData(key, serializedData, 60);
	}
}
