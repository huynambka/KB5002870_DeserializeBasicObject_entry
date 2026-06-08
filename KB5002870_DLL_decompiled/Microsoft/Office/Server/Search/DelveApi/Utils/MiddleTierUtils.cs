using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi.Utils;

internal static class MiddleTierUtils
{
	public sealed class ContentItemByLastModifiedComparer : IComparer<ContentItem>
	{
		public int Compare(ContentItem first, ContentItem second)
		{
			if (first.LastModified > second.LastModified)
			{
				return 1;
			}
			if (first.LastModified < second.LastModified)
			{
				return -1;
			}
			return 0;
		}
	}

	public sealed class ContentItemByTidbitTimestampComparer : IComparer<ContentItem>
	{
		public int Compare(ContentItem first, ContentItem second)
		{
			if (first.Tidbit == null && second.Tidbit == null)
			{
				return 0;
			}
			if ((first.Tidbit != null && second.Tidbit == null) || first.Tidbit.Timestamp > second.Tidbit.Timestamp)
			{
				return 1;
			}
			if ((first.Tidbit == null && second.Tidbit != null) || first.Tidbit.Timestamp < second.Tidbit.Timestamp)
			{
				return -1;
			}
			return 0;
		}
	}

	public sealed class ContentItemByIdComparer : IEqualityComparer<ContentItem>
	{
		public bool Equals(ContentItem first, ContentItem second)
		{
			if (first == null || second == null)
			{
				return false;
			}
			return first.DocId == second.DocId;
		}

		public int GetHashCode(ContentItem obj)
		{
			return obj?.DocId.GetHashCode() ?? 0;
		}
	}

	public sealed class UserByIdComparer : IEqualityComparer<User>
	{
		public bool Equals(User first, User second)
		{
			if (first == null || second == null)
			{
				return false;
			}
			return first.ActorId == second.ActorId;
		}

		public int GetHashCode(User obj)
		{
			return obj?.ActorId.GetHashCode() ?? 0;
		}
	}

	[DataContract]
	internal sealed class DocumentPreviewMetadata
	{
		[DataMember]
		public List<DocumentPreviewMetadataItem> previews { get; set; }

		[DataMember]
		public string token { get; set; }
	}

	[DataContract]
	internal sealed class DocumentPreviewMetadataItem
	{
		[DataMember]
		public int h { get; set; }

		[DataMember]
		public int w { get; set; }

		[DataMember]
		public string src { get; set; }
	}

	private static readonly Regex GetRootUriRegex = new Regex("^(.+/)[^/]+$");

	private static readonly Regex GetNameAndUserEmailFromCompleteOwsProperty = new Regex("^.*?\\|\\s*(.*?)\\s*\\|.*membership\\|(.+@.+)$");

	private static readonly Regex GetNameAndUserEmailFrompartialOwsProperty = new Regex("(.*membership\\|)?(.+@.+)$");

	private static readonly Regex GetNameAndUserEmailFromMinimalOwsProperty = new Regex("^(.+@.+?)\\s*\\|\\s*(.*?)\\s*\\|");

	public static ulong GetActorIdFromBlob(byte[] blob)
	{
		if (blob == null)
		{
			return 0uL;
		}
		string text = null;
		try
		{
			text = Encoding.UTF8.GetString(blob, 0, blob.Length);
			string[] array = text.Split('"');
			return (array.Length < 4) ? 0 : Convert.ToUInt64(array[3]);
		}
		catch (Exception)
		{
			return 0uL;
		}
	}

	public static int GetViewCountFromBlob(byte[] blob)
	{
		if (blob != null)
		{
			string text = Encoding.UTF8.GetString(blob, 0, blob.Length);
			string[] array = text.Split('"');
			if (array.Length >= 4)
			{
				return Convert.ToInt32(array[3]);
			}
			return 0;
		}
		return 0;
	}

	public static string GetStringFromBlobContent(string blobContent)
	{
		if (!string.IsNullOrEmpty(blobContent))
		{
			string[] array = blobContent.Split('"');
			if (array.Length >= 4)
			{
				return array[3];
			}
			return null;
		}
		return null;
	}

	public static bool IsAadObjectId(string userId)
	{
		Guid result;
		return Guid.TryParse(userId, out result);
	}

	public static Uri GetRootUri(ContentItem item)
	{
		if (item.ItemType == ContentItemType.ExternalContent)
		{
			if (!Uri.TryCreate("http://" + item.SiteTitle, UriKind.Absolute, out var result))
			{
				return null;
			}
			return result;
		}
		return GetRootUriWithoutExternalContent(item.Address, item.ItemType);
	}

	public static Uri GetRootUriWithoutExternalContent(string address, ContentItemType itemType)
	{
		Match match = GetRootUriRegex.Match(address);
		if (!match.Success || itemType == ContentItemType.ExternalContent)
		{
			return null;
		}
		string text = match.Groups[1].Value;
		if (itemType == ContentItemType.Video)
		{
			text += "Thumbnails.aspx";
		}
		return SafeCreateUri(text);
	}

	private static Uri SafeCreateUri(string uriString)
	{
		try
		{
			return new Uri(uriString);
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static bool GetNameAndEmailAddressFromUserProperty(string value, out string name, out string email)
	{
		if (!string.IsNullOrEmpty(value))
		{
			Match match = GetNameAndUserEmailFromCompleteOwsProperty.Match(value);
			if (match.Success && match.Groups.Count == 3)
			{
				name = match.Groups[1].Value;
				email = match.Groups[2].Value.ToUpper();
				return true;
			}
			match = GetNameAndUserEmailFromMinimalOwsProperty.Match(value);
			if (match.Success && match.Groups.Count == 3)
			{
				email = match.Groups[1].Value.ToUpper();
				name = match.Groups[2].Value;
				return true;
			}
			match = GetNameAndUserEmailFrompartialOwsProperty.Match(value);
			if (match.Success && match.Groups.Count == 3)
			{
				email = match.Groups[2].Value.ToUpper();
				name = string.Empty;
				return true;
			}
		}
		name = null;
		email = null;
		return false;
	}

	public static bool IsEmail(string input)
	{
		if (string.IsNullOrEmpty(input) || !input.Contains("@"))
		{
			return false;
		}
		return new EmailAddressAttribute().IsValid(input);
	}

	public static string GetAlias(string email)
	{
		if (string.IsNullOrEmpty(email))
		{
			return null;
		}
		int num = email.IndexOf('@');
		if (num >= 0)
		{
			return email.Substring(0, num);
		}
		return email;
	}

	public static Uri Append(this Uri uri, params string[] parts)
	{
		if (parts == null || parts.Length == 0)
		{
			return uri;
		}
		string uriString = parts.Aggregate(uri.AbsoluteUri, (string current, string next) => ConcatUriParts(current, next));
		return new Uri(uriString);
	}

	public static string ConcatUriParts(string part1, string part2)
	{
		if (part1 == null)
		{
			throw new ArgumentNullException("part1");
		}
		if (part2 == null)
		{
			throw new ArgumentNullException("part2");
		}
		return part1.TrimEnd('/') + "/" + part2.TrimStart('/');
	}

	public static IEnumerable<T> Interleave<T>(IEnumerable<T> first, IEnumerable<T> second)
	{
		using IEnumerator<T> enumerator1 = first.GetEnumerator();
		using IEnumerator<T> enumerator2 = second.GetEnumerator();
		while (true)
		{
			bool flag;
			bool hasMore1 = (flag = enumerator1.MoveNext());
			bool flag2;
			bool hasMore2 = (flag2 = enumerator2.MoveNext());
			if (flag || flag2)
			{
				if (hasMore1)
				{
					yield return enumerator1.Current;
				}
				if (hasMore2)
				{
					yield return enumerator2.Current;
				}
				continue;
			}
			break;
		}
	}

	public static T DeserializeJson<T>(string json)
	{
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(T));
		byte[] bytes = Encoding.UTF8.GetBytes(json);
		using MemoryStream stream = new MemoryStream(bytes);
		return (T)dataContractJsonSerializer.ReadObject(stream);
	}

	public static string CompressAndBase64EncodeString(string buffer)
	{
		string result = string.Empty;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			byte[] bytes;
			using (DeflateStream deflateStream = new DeflateStream(memoryStream, CompressionMode.Compress, leaveOpen: true))
			{
				bytes = Encoding.UTF8.GetBytes(buffer);
				deflateStream.Write(bytes, 0, bytes.Length);
			}
			memoryStream.Position = 0L;
			bytes = new byte[memoryStream.Length];
			if (memoryStream.Read(bytes, 0, bytes.Length) > 0)
			{
				result = Convert.ToBase64String(bytes);
			}
		}
		return result;
	}

	public static string Base64DecodeAndDecompressString(string buffer)
	{
		if (!string.IsNullOrEmpty(buffer))
		{
			byte[] array = Convert.FromBase64String(buffer);
			if (array.Length > 0)
			{
				using (MemoryStream stream = new MemoryStream(array))
				{
					using DeflateStream stream2 = new DeflateStream(stream, CompressionMode.Decompress);
					using StreamReader streamReader = new StreamReader(stream2);
					return streamReader.ReadToEnd();
				}
			}
		}
		return buffer;
	}

	public static string[] ConvertQueryStringParameterToArray(string queryStringParameter)
	{
		return (from s in queryStringParameter?.Trim('\'', '"').Split(',')
			select s.Trim('\'', '"', ' ')).ToArray();
	}

	public static T[] ConvertQueryStringParameterToArray<T>(string queryStringParameter, Func<string, T> parseMethod)
	{
		try
		{
			string[] array = ConvertQueryStringParameterToArray(queryStringParameter);
			if (array != null)
			{
				return array.Select(parseMethod).ToArray();
			}
		}
		catch (FormatException)
		{
			throw new MiddleTierBadRequestException(DelveApiErrorCode.ParameterValueNotValid, "Cannot parse query string parameter.");
		}
		return new T[0];
	}

	public static string CreateValueNotValidForParameterString(object value, string parameterName)
	{
		return string.Format(CultureInfo.InvariantCulture, "Value '{0}' not valid for parameter '{1}'.", new object[2] { value, parameterName });
	}

	public static Guid ParseGuidParameterOrThrowBadRequest(string guidString, string parameterName)
	{
		if (string.IsNullOrEmpty(guidString) || !Guid.TryParse(guidString, out var result))
		{
			string message = CreateValueNotValidForParameterString(guidString, parameterName);
			throw new MiddleTierBadRequestException(DelveApiErrorCode.InvalidGuidValue, message);
		}
		return result;
	}

	internal static Exception InvalidArgumentException(string valueString, string parameterName, string detailedError = null)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "Invalid value '{0}' for parameter '{1}'.", new object[2] { valueString, parameterName });
		if (!string.IsNullOrEmpty(detailedError))
		{
			text = text + " " + detailedError;
		}
		return new MiddleTierBadRequestException(DelveApiErrorCode.ParameterValueNotValid, text);
	}

	internal static void ThrowIfParameterNullOrEmpty(string parameterValue, string parameterName)
	{
		if (string.IsNullOrEmpty(parameterValue))
		{
			string message = parameterName + " must be provided.";
			throw new MiddleTierBadRequestException(DelveApiErrorCode.ParameterNullOrEmpty, message);
		}
	}

	internal static string UrlEncodeWithPercent20(string content)
	{
		if (!string.IsNullOrEmpty(content))
		{
			content = WebUtility.UrlEncode(content);
			if (content != null)
			{
				content = content.Replace("+", "%20");
			}
		}
		return content;
	}

	internal static Regex CreateCompiledRegex(string regex)
	{
		return new Regex(regex, RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);
	}

	internal static Guid? TryParseGuid(string guid)
	{
		if (Guid.TryParse(guid, out var result))
		{
			return result;
		}
		return null;
	}
}
