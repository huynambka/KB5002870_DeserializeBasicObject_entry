using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.SharePoint.Administration;

internal class SPFeatureActivationInfoCollection : List<SPFeatureActivationInfo>
{
	private static char[] delimiters = new char[1] { ';' };

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		HashSet<string> hashSet = new HashSet<string>();
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SPFeatureActivationInfo current = enumerator.Current;
				string text = current.ToString();
				if (!hashSet.Contains(text))
				{
					stringBuilder.Append(text);
					hashSet.Add(text);
				}
			}
		}
		return stringBuilder.ToString();
	}

	public static bool TryParse(string input, out SPFeatureActivationInfoCollection result)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		result = null;
		string[] array = input.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);
		SPFeatureActivationInfoCollection sPFeatureActivationInfoCollection = new SPFeatureActivationInfoCollection();
		string[] array2 = array;
		foreach (string input2 in array2)
		{
			SPFeatureActivationInfo result2 = null;
			if (!SPFeatureActivationInfo.TryParse(input2, out result2))
			{
				return false;
			}
			sPFeatureActivationInfoCollection.Add(result2);
		}
		result = sPFeatureActivationInfoCollection;
		return true;
	}
}
