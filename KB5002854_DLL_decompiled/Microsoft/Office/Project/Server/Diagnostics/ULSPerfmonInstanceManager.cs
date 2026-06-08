using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Diagnostics;

internal static class ULSPerfmonInstanceManager
{
	private struct KeyContainer
	{
		public readonly POIDBase Poid;

		public readonly string Name;

		public KeyContainer(POIDBase poid, string name)
		{
			Poid = poid;
			Name = name;
		}

		public override bool Equals(object o)
		{
			if (!(o is KeyContainer keyContainer))
			{
				return false;
			}
			if (Poid == keyContainer.Poid)
			{
				return Name == keyContainer.Name;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return Poid.GetHashCode() ^ Name.GetHashCode();
		}

		public static bool operator ==(KeyContainer a, KeyContainer b)
		{
			return a.Equals(b);
		}

		public static bool operator !=(KeyContainer a, KeyContainer b)
		{
			return !a.Equals(b);
		}
	}

	private static Dictionary<KeyContainer, ULSPerfmonInstance> instanceDictionary = new Dictionary<KeyContainer, ULSPerfmonInstance>();

	internal static ULSPerfmonInstance GetInstance(POIDBase poid, string name)
	{
		KeyContainer key = new KeyContainer(poid, name);
		if (!instanceDictionary.ContainsKey(key))
		{
			lock (instanceDictionary)
			{
				if (!instanceDictionary.ContainsKey(key))
				{
					instanceDictionary[key] = new ULSPerfmonInstance(poid, name);
				}
			}
		}
		return instanceDictionary[key];
	}
}
