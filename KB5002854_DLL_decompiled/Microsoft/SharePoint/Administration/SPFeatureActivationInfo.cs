using System;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.Administration;

internal class SPFeatureActivationInfo
{
	private static char[] delimiters = new char[1] { '|' };

	public Guid FeatureId { get; set; }

	public Guid WebId { get; set; }

	public string FeatureProperties { get; set; }

	public SPFeatureActivationInfo()
	{
	}

	public SPFeatureActivationInfo(Guid featureId, Guid webId, string properties)
	{
		FeatureId = featureId;
		WebId = webId;
		FeatureProperties = properties;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2};", new object[3]
		{
			FeatureId.ToString(),
			WebId.ToString(),
			(FeatureProperties != null) ? Convert.ToBase64String(Encoding.Unicode.GetBytes(FeatureProperties)) : string.Empty
		});
	}

	public static bool TryParse(string input, out SPFeatureActivationInfo result)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		result = null;
		string[] array = input.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length < 2)
		{
			return false;
		}
		Guid result2 = Guid.Empty;
		if (!Guid.TryParse(array[0], out result2))
		{
			return false;
		}
		Guid result3 = Guid.Empty;
		if (!Guid.TryParse(array[1], out result3))
		{
			return false;
		}
		string properties = string.Empty;
		if (array.Length == 3)
		{
			try
			{
				properties = Encoding.Unicode.GetString(Convert.FromBase64String(array[2]));
			}
			catch (FormatException)
			{
				return false;
			}
		}
		result = new SPFeatureActivationInfo(result2, result3, properties);
		return true;
	}
}
