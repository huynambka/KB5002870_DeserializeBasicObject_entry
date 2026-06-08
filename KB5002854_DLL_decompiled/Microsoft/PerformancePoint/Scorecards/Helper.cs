using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Security;

namespace Microsoft.PerformancePoint.Scorecards;

public static class Helper
{
	internal delegate string GetNameDelegate(object o);

	private static readonly Regex EmailAddressRegex = new Regex("^([a-zA-Z0-9_\\-\\.]+)@((\\[[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.)|(([a-zA-Z0-9\\-]+\\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\\]?)$");

	private static readonly char[] UrlDelimChars = new char[3] { ' ', '/', '\\' };

	private static CultureInfo storedCurrentUICulture = CultureInfo.CurrentUICulture;

	private static CultureInfo siteCollectionCurrentCulture = CultureInfo.CurrentCulture;

	public static bool OverrideCultureInfo { get; set; }

	public static void SetStoredCurrentUICulture(CultureInfo cultureInfo)
	{
		storedCurrentUICulture = cultureInfo;
	}

	public static void SetSiteCollectionCurrentCulture(CultureInfo cultureInfo)
	{
		siteCollectionCurrentCulture = cultureInfo;
	}

	public static CultureInfo GetCurrentUICulture()
	{
		if (OverrideCultureInfo)
		{
			return storedCurrentUICulture;
		}
		return CultureInfo.CurrentUICulture;
	}

	public static string GetString(string key)
	{
		return ClientResources.GetString(key);
	}

	public static string GetString(string key, CultureInfo cultureInfo)
	{
		return ClientResources.GetString(key);
	}

	public static int GetInt(string key)
	{
		return int.Parse(ClientResources.GetString(key), CultureInfo.CurrentCulture.NumberFormat);
	}

	public static string BoolToString(bool value)
	{
		if (!value)
		{
			return ClientResources.GetString("False");
		}
		return ClientResources.GetString("True");
	}

	public static FCOContentType GetFCOContentypeIdFromString(string contentTypeId)
	{
		if (!string.IsNullOrEmpty(contentTypeId))
		{
			if (contentTypeId.StartsWith("0x01002DDC53CB1D5F4520BE0568558051291F02", StringComparison.Ordinal))
			{
				return FCOContentType.PpsScorecard;
			}
			if (contentTypeId.StartsWith("0x01002DDC53CB1D5F4520BE0568558051291F01", StringComparison.Ordinal))
			{
				return FCOContentType.PpsKpi;
			}
			if (contentTypeId.StartsWith("0x01002DDC53CB1D5F4520BE0568558051291F03", StringComparison.Ordinal))
			{
				return FCOContentType.PpsIndicator;
			}
			if (contentTypeId.StartsWith("0x01002DDC53CB1D5F4520BE0568558051291F06", StringComparison.Ordinal))
			{
				return FCOContentType.PpsDashboard;
			}
			if (contentTypeId.StartsWith("0x01002DDC53CB1D5F4520BE0568558051291F04", StringComparison.Ordinal))
			{
				return FCOContentType.PpsReportView;
			}
			if (contentTypeId.StartsWith("0x01002DDC53CB1D5F4520BE0568558051291F05", StringComparison.Ordinal))
			{
				return FCOContentType.PpsFilter;
			}
			if (contentTypeId.StartsWith("0x0101004C06BE72B56941358D9BD0B31603EC4D01", StringComparison.Ordinal))
			{
				return FCOContentType.PpsDataSource;
			}
		}
		return FCOContentType.None;
	}

	public static string GetContentTypeString(FirstClassElement element)
	{
		string result = string.Empty;
		if (element != null)
		{
			switch (element.ContentType)
			{
			case FCOContentType.PpsDataSource:
				result = ClientResources.GetString("ContentTypePpsDataSource");
				break;
			case FCOContentType.PpsIndicator:
				result = ClientResources.GetString("ContentTypePpsIndicator");
				break;
			case FCOContentType.PpsDashboard:
				result = ClientResources.GetString("ContentTypePpsDashboard");
				break;
			case FCOContentType.PpsKpi:
				result = ClientResources.GetString("ContentTypePpsKpi");
				break;
			case FCOContentType.PpsScorecard:
				result = ClientResources.GetString("ContentTypePpsScorecard");
				break;
			case FCOContentType.PpsReportView:
				result = ClientResources.GetString("ContentTypeReportView");
				break;
			case FCOContentType.PpsFilter:
				result = ClientResources.GetString("ContentTypePpsFilter");
				break;
			}
		}
		return result;
	}

	public static string GenerateHierarchyCaption(string dimCaption, string hierarchyCaption, bool genShort)
	{
		if (dimCaption == null)
		{
			throw new ArgumentNullException("dimCaption");
		}
		if (hierarchyCaption == null)
		{
			throw new ArgumentNullException("hierarchyCaption");
		}
		dimCaption = dimCaption.Replace('.', ' ');
		hierarchyCaption = hierarchyCaption.Replace('.', ' ');
		if (dimCaption == hierarchyCaption)
		{
			return hierarchyCaption;
		}
		string[] array = dimCaption.Split(' ');
		string[] array2 = hierarchyCaption.Split(' ');
		int num = Math.Min(array.Length, array2.Length);
		int num2 = 0;
		for (int i = 0; i < num && !(array[i] != array2[i]); i++)
		{
			num2++;
		}
		int num3 = array2.Length - num2;
		StringBuilder stringBuilder = new StringBuilder();
		if (!genShort)
		{
			stringBuilder.Append(dimCaption);
		}
		if (num3 > 0)
		{
			for (int j = 0; j < num3; j++)
			{
				int num4 = array2.Length - num3 + j;
				if (j != 0 || !genShort)
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append(array2[num4]);
			}
		}
		else
		{
			stringBuilder.Append(hierarchyCaption);
		}
		return stringBuilder.ToString();
	}

	public static MemoryStream BitmapStreamFromString(string imageData)
	{
		if (imageData == null)
		{
			throw new ArgumentNullException("imageData");
		}
		StringBuilder stringBuilder = new StringBuilder(imageData, imageData.Length);
		stringBuilder.Replace("\r\n", string.Empty);
		stringBuilder.Replace(" ", string.Empty);
		string text = stringBuilder.ToString();
		byte[] array = new byte[text.Length];
		array = Convert.FromBase64String(text);
		return new MemoryStream(array);
	}

	public static Image ImageFromBase64String(string imageData)
	{
		return Image.FromStream(BitmapStreamFromString(imageData));
	}

	public static string GetBase64StringForImage(Bitmap image)
	{
		if (image == null)
		{
			throw new ArgumentNullException("image");
		}
		Stream stream = new MemoryStream();
		image.Save(stream, ImageFormat.Gif);
		image.MakeTransparent();
		byte[] array = new byte[stream.Length];
		stream.Position = 0L;
		stream.Read(array, 0, (int)stream.Length);
		return Convert.ToBase64String(array, 0, array.Length);
	}

	internal static void CheckDiff(DiffCollection diffs, string fieldChanged, object newItem, object oldItem)
	{
		if (oldItem != null && newItem != null)
		{
			IDiffable diffable = newItem as IDiffable;
			IDiffable diffable2 = oldItem as IDiffable;
			if (diffable != null && diffable2 != null)
			{
				string format = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("Diff_SubField_Format"), new object[2] { fieldChanged, "{0}" });
				diffs.AddRangeWithFormat(diffable.Diff(oldItem), format);
			}
			else if (!oldItem.Equals(newItem))
			{
				string displayValue = GetDisplayValue(oldItem);
				string displayValue2 = GetDisplayValue(newItem);
				diffs.Add(new Diff(fieldChanged, displayValue, displayValue2));
			}
		}
		else if (oldItem != null && newItem == null)
		{
			string displayValue3 = GetDisplayValue(oldItem);
			diffs.Add(new Diff(fieldChanged, displayValue3, ClientResources.GetString("NewValueMissing")));
		}
		else if (oldItem == null && newItem != null)
		{
			string displayValue4 = GetDisplayValue(newItem);
			diffs.Add(new Diff(fieldChanged, ClientResources.GetString("OldValueMissing"), displayValue4));
		}
	}

	private static string GetDisplayValue(object o)
	{
		return (o.GetType().IsValueType || o is string) ? o.ToString() : ClientResources.GetString("ComplexData");
	}

	internal static void ValidateStringFieldLength(string fieldValue, string fieldName, string fieldTypeOrName, RepositoryLocation objectLoc, string errorMessage, ErrorCode errorCode, int lengthToCompare)
	{
		if (fieldValue != null && fieldValue.Length > lengthToCompare)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, errorMessage, new object[3] { fieldName, fieldTypeOrName, objectLoc }), errorCode);
		}
	}

	internal static void ValidateStringFieldLength(string fieldValue, string fieldName, string fieldTypeOrName, Guid objectId, string errorMessage, ErrorCode errorCode, int lengthToCompare)
	{
		if (fieldValue != null && fieldValue.Length > lengthToCompare)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, errorMessage, new object[3] { fieldName, fieldTypeOrName, objectId }), errorCode);
		}
	}

	internal static void ValidateTextFieldLength(string objectName, string fieldName, string fieldValue, int lengthToCompare)
	{
		if (fieldValue != null && fieldValue.Length > lengthToCompare)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("Validation_TooLong"), new object[3] { objectName, fieldName, lengthToCompare }), ErrorCode.InvalidTextLength);
		}
	}

	internal static DiffCollection CheckGridHeaderItemCollectionDiff(List<GridHeaderItem> newCollection, List<GridHeaderItem> oldCollection)
	{
		GetNameDelegate getNameDelegate = delegate(object o)
		{
			GridHeaderItem gridHeaderItem = (GridHeaderItem)o;
			return gridHeaderItem.DisplayText;
		};
		return CheckGenericCollectionDiff(newCollection, oldCollection, getNameDelegate);
	}

	internal static DiffCollection CheckGenericCollectionDiff(IList newCollection, IList oldCollection, GetNameDelegate getNameDelegate)
	{
		DiffCollection diffCollection = new DiffCollection();
		new Hashtable();
		int i;
		for (i = 0; i < newCollection.Count; i++)
		{
			object obj = newCollection[i];
			if (i < oldCollection.Count)
			{
				object oldItem = oldCollection[i];
				CheckDiff(diffCollection, getNameDelegate(obj), obj, oldItem);
			}
			else
			{
				diffCollection.Add(new Diff(getNameDelegate(obj), ClientResources.GetString("OldValueMissing"), getNameDelegate(obj)));
			}
		}
		for (; i < oldCollection.Count; i++)
		{
			object o = oldCollection[i];
			diffCollection.Add(new Diff(getNameDelegate(o), getNameDelegate(o), ClientResources.GetString("NewValueMissing")));
		}
		return diffCollection;
	}

	internal static void ValidateIntField(int fieldValue, int valueToCompare, int minValue, int maxValue, string fieldName, string fieldTypeOrName, RepositoryLocation objectLoc, string errorMessage, ErrorCode errorCode)
	{
		if (fieldValue < valueToCompare || fieldValue > maxValue || fieldValue < minValue)
		{
			if (!RepositoryLocation.IsNullOrEmpty(objectLoc))
			{
				throw new BpmException(string.Format(CultureInfo.CurrentCulture, errorMessage, new object[3] { fieldName, fieldTypeOrName, objectLoc }), errorCode);
			}
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, errorMessage, new object[2] { fieldName, fieldTypeOrName }), errorCode);
		}
	}

	internal static void ValidateIntField(int fieldValue, int valueToCompare, int minValue, int maxValue, string fieldName, string fieldTypeOrName, Guid objectId, string errorMessage, ErrorCode errorCode)
	{
		if (fieldValue < valueToCompare || fieldValue > maxValue || fieldValue < minValue)
		{
			if (objectId != Guid.Empty)
			{
				throw new BpmException(string.Format(CultureInfo.CurrentCulture, errorMessage, new object[3] { fieldName, fieldTypeOrName, objectId }), errorCode);
			}
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, errorMessage, new object[2] { fieldName, fieldTypeOrName }), errorCode);
		}
	}

	internal static void ValidateDecimalField(decimal fieldValue, decimal valueToCompare, decimal minValue, decimal maxValue, string fieldName, string fieldTypeOrName, RepositoryLocation objectLoc, string errorMessage, ErrorCode errorCode)
	{
		if (fieldValue < valueToCompare || fieldValue > maxValue || fieldValue < minValue)
		{
			if (!RepositoryLocation.IsNullOrEmpty(objectLoc))
			{
				throw new BpmException(string.Format(CultureInfo.CurrentCulture, errorMessage, new object[3] { fieldName, fieldTypeOrName, objectLoc }), errorCode);
			}
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, errorMessage, new object[2] { fieldName, fieldTypeOrName }), errorCode);
		}
	}

	internal static void ValidateDecimalField(decimal fieldValue, decimal valueToCompare, decimal minValue, decimal maxValue, string fieldName, string fieldTypeOrName, Guid objectId, string errorMessage, ErrorCode errorCode)
	{
		if (fieldValue < valueToCompare || fieldValue > maxValue || fieldValue < minValue)
		{
			if (objectId != Guid.Empty)
			{
				throw new BpmException(string.Format(CultureInfo.CurrentCulture, errorMessage, new object[3] { fieldName, fieldTypeOrName, objectId }), errorCode);
			}
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, errorMessage, new object[2] { fieldName, fieldTypeOrName }), errorCode);
		}
	}

	internal static void ValidateLongField(long fieldValue, long valueToCompare, string fieldName, string fieldTypeOrName, RepositoryLocation objectLoc, string errorMessage, ErrorCode errorCode)
	{
		if (fieldValue < valueToCompare || fieldValue > long.MaxValue || fieldValue < long.MinValue)
		{
			if (!RepositoryLocation.IsNullOrEmpty(objectLoc))
			{
				throw new BpmException(string.Format(CultureInfo.CurrentCulture, errorMessage, new object[3] { fieldName, fieldTypeOrName, objectLoc }), errorCode);
			}
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, errorMessage, new object[2] { fieldName, fieldTypeOrName }), errorCode);
		}
	}

	internal static void ValidateLongField(long fieldValue, long valueToCompare, string fieldName, string fieldTypeOrName, Guid objectId, string errorMessage, ErrorCode errorCode)
	{
		if (fieldValue < valueToCompare || fieldValue > long.MaxValue || fieldValue < long.MinValue)
		{
			if (objectId != Guid.Empty)
			{
				throw new BpmException(string.Format(CultureInfo.CurrentCulture, errorMessage, new object[3] { fieldName, fieldTypeOrName, objectId }), errorCode);
			}
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, errorMessage, new object[2] { fieldName, fieldTypeOrName }), errorCode);
		}
	}

	internal static void ValidateFloatField(float fieldValue, float valueToCompare, string fieldName, string fieldTypeOrName, RepositoryLocation objectLoc, string errorMessage, ErrorCode errorCode)
	{
		if (fieldValue < valueToCompare)
		{
			if (!RepositoryLocation.IsNullOrEmpty(objectLoc))
			{
				throw new BpmException(string.Format(CultureInfo.CurrentCulture, errorMessage, new object[3] { fieldName, fieldTypeOrName, objectLoc }), errorCode);
			}
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, errorMessage, new object[2] { fieldName, fieldTypeOrName }), errorCode);
		}
	}

	internal static void ValidateFloatField(float fieldValue, float valueToCompare, string fieldName, string fieldTypeOrName, Guid objectId, string errorMessage, ErrorCode errorCode)
	{
		if (fieldValue < valueToCompare)
		{
			if (objectId != Guid.Empty)
			{
				throw new BpmException(string.Format(CultureInfo.CurrentCulture, errorMessage, new object[3] { fieldName, fieldTypeOrName, objectId }), errorCode);
			}
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, errorMessage, new object[2] { fieldName, fieldTypeOrName }), errorCode);
		}
	}

	internal static void ValidateStringFieldComplete(string fieldValue, string fieldName, string fieldTypeOrName, RepositoryLocation objectLoc, string errorMessage, ErrorCode errorCode)
	{
		if (fieldValue == null || (fieldValue != null && fieldValue.Trim().Length == 0))
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, errorMessage, new object[3] { fieldName, fieldTypeOrName, objectLoc }), errorCode);
		}
	}

	internal static void ValidateStringFieldComplete(string fieldValue, string fieldName, string fieldTypeOrName, Guid objectId, string errorMessage, ErrorCode errorCode)
	{
		if (fieldValue == null || (fieldValue != null && fieldValue.Trim().Length == 0))
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, errorMessage, new object[3] { fieldName, fieldTypeOrName, objectId }), errorCode);
		}
	}

	internal static Diff GetDiff(string displayName, object newItem, object oldItem)
	{
		if (oldItem == null && newItem == null)
		{
			return null;
		}
		if ((oldItem != null && newItem == null) || (oldItem == null && newItem != null))
		{
			return new Diff(displayName, oldItem?.ToString(), newItem?.ToString());
		}
		if (!oldItem.Equals(newItem))
		{
			return new Diff(displayName, oldItem.ToString(), newItem.ToString());
		}
		return null;
	}

	public static string ConvertNonAsciiToDecimal(string value)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrEmpty(value))
		{
			foreach (char c in value)
			{
				if (c > '\u007f')
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "&#{0};", new object[1] { (int)c }));
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
		}
		return stringBuilder.ToString();
	}

	public static string CombineUrls(string left, string right)
	{
		string text = string.Empty;
		if (!string.IsNullOrEmpty(left))
		{
			text += left.TrimEnd(UrlDelimChars);
			text += "/";
			if (!string.IsNullOrEmpty(right))
			{
				text += right.TrimStart(UrlDelimChars);
			}
		}
		return text;
	}

	public static CultureInfo GetCurrentCulture()
	{
		if (OverrideCultureInfo)
		{
			return siteCollectionCurrentCulture;
		}
		CultureInfo cultureInfo = CultureInfo.CurrentCulture;
		if (cultureInfo.IsNeutralCulture)
		{
			try
			{
				cultureInfo = CultureInfo.GetCultureInfo(cultureInfo.TextInfo.CultureName);
			}
			catch
			{
				cultureInfo = CultureInfo.CurrentCulture;
			}
		}
		return cultureInfo;
	}

	public static string FixUpUrl(string url)
	{
		bool flag = false;
		if (string.IsNullOrEmpty(url))
		{
			return string.Empty;
		}
		string text = url.Trim().Trim(UrlDelimChars);
		try
		{
			Uri uri = new Uri(text, UriKind.RelativeOrAbsolute);
			flag = uri.IsAbsoluteUri;
		}
		catch (UriFormatException)
		{
		}
		if (!flag)
		{
			text = "/" + text;
		}
		return text;
	}

	[Obsolete("Use CreateHashKey where possible", false)]
	public static string HashString(string str)
	{
		byte[] bytes = new UTF8Encoding().GetBytes(str);
		byte[] array = ((HashAlgorithm)CryptoConfig.CreateFromName("MD5")).ComputeHash(bytes);
		return BitConverter.ToString(array).Replace("-", string.Empty).ToUpperInvariant();
	}

	public static string CreateHashKey(string str)
	{
		byte[] bytes = new UTF8Encoding().GetBytes(str);
		byte[] array = new SHA256CryptoServiceProvider().ComputeHash(bytes);
		return BitConverter.ToString(array).Replace("-", string.Empty).ToUpperInvariant();
	}

	public static Guid StringToHashGuid(string str)
	{
		byte[] bytes = new UTF8Encoding().GetBytes(str);
		byte[] sourceArray = new SHA256CryptoServiceProvider().ComputeHash(bytes);
		byte[] array = new byte[16];
		Array.Copy(sourceArray, array, 16);
		return new Guid(array);
	}

	public static string GetCompressedBase64StringFromObject(object o)
	{
		if (o == null)
		{
			return "";
		}
		string text = null;
		using MemoryStream memoryStream = new MemoryStream();
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Serialize(memoryStream, o);
		byte[] array2;
		using (MemoryStream memoryStream2 = new MemoryStream())
		{
			using (GZipStream gZipStream = new GZipStream(memoryStream2, CompressionMode.Compress, leaveOpen: true))
			{
				byte[] array = memoryStream.ToArray();
				gZipStream.Write(array, 0, array.Length);
			}
			memoryStream2.Close();
			array2 = memoryStream2.ToArray();
		}
		return Convert.ToBase64String(array2, 0, array2.Length);
	}

	public static object GetObjectFromCompressedBase64String(string base64String, Type[] ExpectedSerializationTypes)
	{
		if (base64String == null || base64String.Length == 0)
		{
			return null;
		}
		object obj = null;
		byte[] buffer = Convert.FromBase64String(base64String);
		using MemoryStream memoryStream = new MemoryStream(buffer);
		memoryStream.Position = 0L;
		GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress);
		try
		{
			return BinarySerialization.Deserialize((Stream)gZipStream, (XmlValidator)null, (IEnumerable<Type>)null);
		}
		catch (SafeSerialization.BlockedTypeException ex)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Scorecards: Unexpected serialized type {0} found.", new object[1] { ex.Message }));
		}
	}

	public static bool IsValidEmailAddress(string emailAddress)
	{
		if (emailAddress == null)
		{
			return false;
		}
		return EmailAddressRegex.IsMatch(emailAddress.Trim());
	}

	public static List<Member> GetMemberSetFromCalculatedMember(Member calcMember, string dimensionName)
	{
		List<Member> list = new List<Member>();
		string text = null;
		try
		{
			Type[] expectedSerializationTypes = new Type[1] { typeof(string) };
			text = GetObjectFromCompressedBase64String(calcMember.UniqueName, expectedSerializationTypes) as string;
		}
		catch
		{
			return list;
		}
		if (!string.IsNullOrEmpty(text))
		{
			StringCollection stringCollection = new StringCollection();
			while (text.Length >= 0)
			{
				int num = text.IndexOf(Constants.InnerDelimiter, StringComparison.Ordinal);
				if (-1 == num)
				{
					stringCollection.Add(text);
					break;
				}
				stringCollection.Add(text.Substring(0, num));
				text = text.Substring(num + Constants.InnerDelimiter.Length);
			}
			StringEnumerator enumerator = stringCollection.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					Member member = new Member();
					member.UniqueName = current;
					member.DimensionUniqueName = dimensionName;
					list.Add(member);
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
		return list;
	}
}
