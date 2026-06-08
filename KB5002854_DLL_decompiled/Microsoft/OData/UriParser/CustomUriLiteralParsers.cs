using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class CustomUriLiteralParsers : IUriLiteralParser
{
	private sealed class UriLiteralParserPerEdmType
	{
		internal IEdmTypeReference EdmTypeOfUriParser { get; set; }

		internal IUriLiteralParser UriLiteralParser { get; set; }
	}

	private static readonly object Locker = new object();

	private static List<IUriLiteralParser> customUriLiteralParsers = new List<IUriLiteralParser>();

	private static List<UriLiteralParserPerEdmType> customUriLiteralParserPerEdmType = new List<UriLiteralParserPerEdmType>();

	private static CustomUriLiteralParsers singleInstance;

	internal static CustomUriLiteralParsers Instance
	{
		get
		{
			if (singleInstance == null)
			{
				singleInstance = new CustomUriLiteralParsers();
			}
			return singleInstance;
		}
	}

	private CustomUriLiteralParsers()
	{
	}

	public object ParseUriStringToType(string text, IEdmTypeReference targetType, out UriLiteralParsingException parsingException)
	{
		lock (Locker)
		{
			IUriLiteralParser uriLiteralParserByEdmType = GetUriLiteralParserByEdmType(targetType);
			if (uriLiteralParserByEdmType != null)
			{
				return uriLiteralParserByEdmType.ParseUriStringToType(text, targetType, out parsingException);
			}
			foreach (IUriLiteralParser customUriLiteralParser in customUriLiteralParsers)
			{
				object obj = customUriLiteralParser.ParseUriStringToType(text, targetType, out parsingException);
				if (parsingException != null)
				{
					return null;
				}
				if (obj != null)
				{
					return obj;
				}
			}
		}
		parsingException = null;
		return null;
	}

	public static void AddCustomUriLiteralParser(IUriLiteralParser customUriLiteralParser)
	{
		ExceptionUtils.CheckArgumentNotNull(customUriLiteralParser, "customUriLiteralParser");
		lock (Locker)
		{
			if (customUriLiteralParsers.Contains(customUriLiteralParser))
			{
				throw new ODataException(Strings.UriCustomTypeParsers_AddCustomUriTypeParserAlreadyExists);
			}
			customUriLiteralParsers.Add(customUriLiteralParser);
		}
	}

	public static void AddCustomUriLiteralParser(IEdmTypeReference edmTypeReference, IUriLiteralParser customUriLiteralParser)
	{
		ExceptionUtils.CheckArgumentNotNull(customUriLiteralParser, "customUriLiteralParser");
		ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(edmTypeReference, "edmTypeReference");
		lock (Locker)
		{
			if (IsEdmTypeAlreadyRegistered(edmTypeReference))
			{
				throw new ODataException(Strings.UriCustomTypeParsers_AddCustomUriTypeParserEdmTypeExists(ExtensionMethods.FullName(edmTypeReference)));
			}
			customUriLiteralParserPerEdmType.Add(new UriLiteralParserPerEdmType
			{
				EdmTypeOfUriParser = edmTypeReference,
				UriLiteralParser = customUriLiteralParser
			});
		}
	}

	public static bool RemoveCustomUriLiteralParser(IUriLiteralParser customUriLiteralParser)
	{
		ExceptionUtils.CheckArgumentNotNull(customUriLiteralParser, "customUriLiteralParser");
		lock (Locker)
		{
			int num = customUriLiteralParserPerEdmType.RemoveAll((UriLiteralParserPerEdmType parser) => parser.UriLiteralParser.Equals(customUriLiteralParser));
			bool flag = customUriLiteralParsers.Remove(customUriLiteralParser);
			return num > 0 || flag;
		}
	}

	private static bool IsEdmTypeAlreadyRegistered(IEdmTypeReference edmTypeReference)
	{
		return customUriLiteralParserPerEdmType.Any((UriLiteralParserPerEdmType uriParserOfEdmType) => EdmElementComparer.IsEquivalentTo(uriParserOfEdmType.EdmTypeOfUriParser, edmTypeReference));
	}

	private static IUriLiteralParser GetUriLiteralParserByEdmType(IEdmTypeReference edmTypeReference)
	{
		return customUriLiteralParserPerEdmType.FirstOrDefault((UriLiteralParserPerEdmType uriParserOfEdmType) => EdmElementComparer.IsEquivalentTo(uriParserOfEdmType.EdmTypeOfUriParser, edmTypeReference))?.UriLiteralParser;
	}
}
