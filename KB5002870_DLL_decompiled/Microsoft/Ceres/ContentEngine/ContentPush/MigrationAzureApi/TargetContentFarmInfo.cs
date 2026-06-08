using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.Ceres.ContentEngine.ContentPush.Encryption;

namespace Microsoft.Ceres.ContentEngine.ContentPush.MigrationAzureApi;

internal sealed class TargetContentFarmInfo
{
	internal IList<X509Certificate2> Certificates { get; set; }

	internal string ContentFarmLabel { get; set; }

	internal string SCSEndpointUrl { get; set; }

	internal static TargetContentFarmInfo CreateFromTargetContentFarmInfoHttpItem(string targetContentFarmLabel, TargetContentFarmInfoWrapperItem item, X509Store store)
	{
		if (item == null || string.IsNullOrEmpty(item.data))
		{
			throw new ArgumentException("Can't process target content farm info because it is empty");
		}
		string formatedString = Encoding.UTF8.GetString(Convert.FromBase64String(item.data));
		string formatedString2 = Signing.CheckSignatureAndExtractData(formatedString, store);
		string text = ExtractValueByKey(formatedString2, "ContentFarmSCSLabel");
		string text2 = ExtractValueByKey(formatedString2, "ScsEndpointUrl");
		string text3 = ExtractValueByKey(formatedString2, "Certificates");
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text3))
		{
			throw new ArgumentException("Target content farm info is not correct. Mandatory fields have empty value");
		}
		if (!targetContentFarmLabel.Equals(text, StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException("Target content farm info doesn't match provided farm id");
		}
		string[] array = text3.Split(',');
		List<X509Certificate2> list = new List<X509Certificate2>();
		string[] array2 = array;
		foreach (string s in array2)
		{
			X509Certificate2 item2 = new X509Certificate2(Convert.FromBase64String(s));
			list.Add(item2);
		}
		TargetContentFarmInfo targetContentFarmInfo = new TargetContentFarmInfo();
		targetContentFarmInfo.ContentFarmLabel = text;
		targetContentFarmInfo.SCSEndpointUrl = text2;
		targetContentFarmInfo.Certificates = list;
		return targetContentFarmInfo;
	}

	private static string ExtractValueByKey(string formatedString, string key)
	{
		int num = formatedString.IndexOf(key);
		if (num == -1)
		{
			throw new ArgumentException("Formated string is in wrong format");
		}
		num += key.Length + 1;
		int num2 = 0;
		num2 = formatedString.IndexOf("}", num);
		if (num2 == -1)
		{
			throw new ArgumentException("Formated string is in wrong format");
		}
		return formatedString.Substring(num, num2 - num);
	}
}
