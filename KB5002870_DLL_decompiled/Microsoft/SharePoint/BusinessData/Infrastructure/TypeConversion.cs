using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TypeConversion : InterpretedRule
{
	private Type from;

	private Type to;

	private Type toNullableArgument;

	private Type fromNullableArgument;

	private string fromTypeName;

	private string toTypeName;

	private bool toNullable;

	private bool fromNullable;

	private CultureInfo fromCulture;

	private string fromCultureName;

	private int specialCase;

	public string LobTypeName => fromTypeName;

	public string BdcTypeName => toTypeName;

	public string LobLocale => fromCultureName;

	internal override char TypeCode => 'T';

	internal override string RuleName => "ConvertType";

	public TypeConversion(string lobType, string bdcType, string lobLocale)
		: this(lobType, bdcType)
	{
		if (!string.IsNullOrEmpty(lobLocale))
		{
			fromCultureName = lobLocale.Trim();
			fromCulture = CultureInfo.GetCultureInfo(fromCultureName);
		}
	}

	public TypeConversion(string lobType, string bdcType)
	{
		if (lobType == null)
		{
			throw new ArgumentNullException("lobType");
		}
		if (bdcType == null)
		{
			throw new ArgumentNullException("bdcType");
		}
		fromTypeName = lobType;
		toTypeName = bdcType;
	}

	internal TypeConversion(IDictionary<string, string> configuration)
	{
		fromTypeName = configuration["LOBType"];
		toTypeName = configuration["BDCType"];
		if (configuration.TryGetValue("LOBLocale", out fromCultureName))
		{
			fromCultureName = fromCultureName.Trim();
		}
	}

	internal override IDictionary<string, string> GetConfiguration()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("LOBType", fromTypeName);
		dictionary.Add("BDCType", toTypeName);
		if (!string.IsNullOrEmpty(fromCultureName))
		{
			dictionary.Add("LOBLocale", fromCultureName);
		}
		return dictionary;
	}

	internal override void Initialize(ILobSystemStruct lobSystemStruct)
	{
		Exception ex = null;
		try
		{
			from = DotNetTypeReflector.Instance.ResolveDotNetType(fromTypeName, lobSystemStruct);
		}
		catch (TypeLoadException ex2)
		{
			ex = ex2;
		}
		catch (FileNotFoundException ex3)
		{
			ex = ex3;
		}
		catch (FileLoadException ex4)
		{
			ex = ex4;
		}
		catch (ArgumentException ex5)
		{
			ex = ex5;
		}
		if (ex != null)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeInterpretation_InvalidType"), new object[1] { fromTypeName }), ex);
		}
		try
		{
			to = Type.GetType(toTypeName.Replace(" ", ""), throwOnError: true);
		}
		catch (TypeLoadException ex6)
		{
			ex = ex6;
		}
		catch (FileNotFoundException ex7)
		{
			ex = ex7;
		}
		catch (FileLoadException ex8)
		{
			ex = ex8;
		}
		catch (ArgumentException ex9)
		{
			ex = ex9;
		}
		if (ex != null)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeInterpretation_InvalidType"), new object[1] { toTypeName }), ex);
		}
		if (from == typeof(string) && to == typeof(Guid))
		{
			specialCase = 1;
		}
		else if (from == typeof(Guid) && to == typeof(string))
		{
			specialCase = -1;
		}
		else if (from == typeof(string) && to == typeof(Guid?))
		{
			specialCase = 2;
		}
		else if (from == typeof(Guid?) && to == typeof(string))
		{
			specialCase = -2;
		}
		else if (from == typeof(string) && to.IsEnum)
		{
			specialCase = 3;
		}
		else if (from.IsEnum && to == typeof(string))
		{
			specialCase = -3;
		}
		else if (from == typeof(string) && to == typeof(DateTime?))
		{
			specialCase = 4;
		}
		else if (from == typeof(DateTime?) && to == typeof(string))
		{
			specialCase = -4;
		}
		else if (from == typeof(string) && to == typeof(DateTime))
		{
			specialCase = 5;
		}
		else if (from == typeof(DateTime) && to == typeof(string))
		{
			specialCase = -5;
		}
		else if (from == typeof(string) && to == typeof(Uri))
		{
			specialCase = 6;
		}
		else if (from == typeof(Uri) && to == typeof(string))
		{
			specialCase = -6;
		}
		else if (from == typeof(DateTime) && to == typeof(DateTimeOffset))
		{
			specialCase = 7;
		}
		else if (from == typeof(DateTimeOffset) && to == typeof(DateTime))
		{
			specialCase = -7;
		}
		else if (from == typeof(DateTime?) && to == typeof(DateTimeOffset?))
		{
			specialCase = 8;
		}
		else if (from == typeof(DateTimeOffset?) && to == typeof(DateTime?))
		{
			specialCase = -8;
		}
		toNullable = to.IsGenericType && to.GetGenericTypeDefinition() == typeof(Nullable<>);
		fromNullable = from.IsGenericType && from.GetGenericTypeDefinition() == typeof(Nullable<>);
		if (toNullable)
		{
			toNullableArgument = to.GetGenericArguments()[0];
		}
		if (fromNullable)
		{
			fromNullableArgument = from.GetGenericArguments()[0];
		}
		if (fromCulture == null)
		{
			if (!string.IsNullOrEmpty(fromCultureName))
			{
				fromCulture = CultureInfo.GetCultureInfo(fromCultureName);
			}
			else
			{
				fromCulture = CultureInfo.CurrentCulture;
			}
		}
	}

	private bool HandleSpecialCase(int specialCaseNumber, ref object value, Type target, CultureInfo cultureToUse)
	{
		switch (specialCaseNumber)
		{
		case 1:
			value = new Guid((string)value);
			break;
		case -1:
			value = ((Guid)value).ToString(null, cultureToUse);
			break;
		case 2:
			if (value != null)
			{
				value = new Guid((string)value);
			}
			break;
		case -2:
			if (value != null)
			{
				value = ((Guid?)value).Value.ToString(null, cultureToUse);
			}
			break;
		case 3:
			value = Enum.Parse(target, (string)value);
			break;
		case -3:
			value = Enum.GetName(target, value);
			break;
		case 4:
			if (value != null)
			{
				value = DateTime.Parse((string)value, cultureToUse, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
			}
			break;
		case -4:
			if (value != null)
			{
				value = ((DateTime?)value).Value.ToString("u", cultureToUse);
			}
			break;
		case 5:
			value = DateTime.Parse((string)value, cultureToUse, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
			break;
		case -5:
			value = ((DateTime)value).ToString("u", cultureToUse);
			break;
		case 6:
			if (value != null)
			{
				string text = (string)value;
				if (text.Length > 0)
				{
					value = new Uri(text);
				}
				else
				{
					value = null;
				}
			}
			break;
		case -6:
			if (value != null)
			{
				value = ((Uri)value).ToString();
			}
			break;
		case 7:
			if (value != null)
			{
				value = new DateTimeOffset((DateTime)value);
			}
			break;
		case -7:
			if (value != null)
			{
				value = ConvertFromDateTimeOffset((DateTimeOffset)value);
			}
			break;
		case 8:
		{
			DateTime? dateTime = (DateTime?)value;
			if (dateTime.HasValue)
			{
				value = new DateTimeOffset?(dateTime.Value);
			}
			break;
		}
		case -8:
		{
			DateTimeOffset? dateTimeOffset = (DateTimeOffset?)value;
			if (dateTimeOffset.HasValue)
			{
				DateTime value2 = ConvertFromDateTimeOffset(dateTimeOffset.Value);
				value = new DateTime?(value2);
			}
			break;
		}
		default:
			return false;
		}
		return true;
	}

	private static DateTime ConvertFromDateTimeOffset(DateTimeOffset dateTimeOffset)
	{
		if (dateTimeOffset.Offset.Equals(TimeSpan.Zero))
		{
			return dateTimeOffset.UtcDateTime;
		}
		if (dateTimeOffset.Offset.Equals(TimeZoneInfo.Local.GetUtcOffset(dateTimeOffset.DateTime)))
		{
			return DateTime.SpecifyKind(dateTimeOffset.DateTime, DateTimeKind.Local);
		}
		return dateTimeOffset.DateTime;
	}

	private static bool IsTypeAffectedByCulture(Type type)
	{
		return type == typeof(string);
	}

	internal override void Apply(ref object value)
	{
		CultureInfo cultureInfo = (IsTypeAffectedByCulture(from) ? fromCulture : ((!IsTypeAffectedByCulture(to)) ? CultureInfo.InvariantCulture : CultureInfo.CurrentCulture));
		if (HandleSpecialCase(specialCase, ref value, (specialCase > 0) ? to : from, cultureInfo))
		{
			return;
		}
		if (toNullable)
		{
			if (value != null)
			{
				if (value is string { Length: 0 })
				{
					value = null;
					return;
				}
				value = Convert.ChangeType(value, toNullableArgument, cultureInfo);
				value = Activator.CreateInstance(to, value);
			}
		}
		else
		{
			value = Convert.ChangeType(value, to, cultureInfo);
		}
	}

	internal override void ReverseApply(ref object value)
	{
		CultureInfo cultureInfo = (IsTypeAffectedByCulture(to) ? CultureInfo.CurrentCulture : ((!IsTypeAffectedByCulture(from)) ? CultureInfo.InvariantCulture : fromCulture));
		if (HandleSpecialCase(-specialCase, ref value, (specialCase > 0) ? to : from, cultureInfo))
		{
			return;
		}
		if (fromNullable)
		{
			if (value != null)
			{
				if (value is string { Length: 0 })
				{
					value = null;
					return;
				}
				value = Convert.ChangeType(value, fromNullableArgument, cultureInfo);
				value = Activator.CreateInstance(from, value);
			}
		}
		else
		{
			value = Convert.ChangeType(value, from, cultureInfo);
		}
	}

	internal override void ApplyToType(ref Type type)
	{
		type = to;
	}

	internal override void ApplyToTypeName(ref string typeName)
	{
		typeName = toTypeName.Trim().Replace(" ", "");
	}

	internal override bool CanApplyToType(Type type)
	{
		return type == from;
	}

	internal static InterpretedRule SpecificDeserialization(string serialized)
	{
		IList<string> list = Util.Split('\t', serialized);
		IList<string> list2 = list[1].Split(new char[1] { '\n' }, StringSplitOptions.None);
		return new TypeConversion(list[0], list2[0], list2[1]);
	}

	internal override string SpecificSerialization()
	{
		return string.Format(CultureInfo.CurrentCulture, "{0}\t{1}\n{2}", new object[3]
		{
			fromTypeName,
			toTypeName,
			fromCultureName ?? ""
		});
	}
}
