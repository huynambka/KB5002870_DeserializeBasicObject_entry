using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x0200360C RID: 13836
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class TypeConversion : InterpretedRule
	{
		// Token: 0x060202FA RID: 131834 RVA: 0x00B270BD File Offset: 0x00B252BD
		public TypeConversion(string lobType, string bdcType, string lobLocale)
			: this(lobType, bdcType)
		{
			if (!string.IsNullOrEmpty(lobLocale))
			{
				this.fromCultureName = lobLocale.Trim();
				this.fromCulture = CultureInfo.GetCultureInfo(this.fromCultureName);
			}
		}

		// Token: 0x060202FB RID: 131835 RVA: 0x00B270EC File Offset: 0x00B252EC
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
			this.fromTypeName = lobType;
			this.toTypeName = bdcType;
		}

		// Token: 0x060202FC RID: 131836 RVA: 0x00B27120 File Offset: 0x00B25320
		internal TypeConversion(IDictionary<string, string> configuration)
		{
			this.fromTypeName = configuration["LOBType"];
			this.toTypeName = configuration["BDCType"];
			if (configuration.TryGetValue("LOBLocale", out this.fromCultureName))
			{
				this.fromCultureName = this.fromCultureName.Trim();
			}
		}

		// Token: 0x060202FD RID: 131837 RVA: 0x00B2717C File Offset: 0x00B2537C
		internal override IDictionary<string, string> GetConfiguration()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("LOBType", this.fromTypeName);
			dictionary.Add("BDCType", this.toTypeName);
			if (!string.IsNullOrEmpty(this.fromCultureName))
			{
				dictionary.Add("LOBLocale", this.fromCultureName);
			}
			return dictionary;
		}

		// Token: 0x1700A4E6 RID: 42214
		// (get) Token: 0x060202FE RID: 131838 RVA: 0x00B271D0 File Offset: 0x00B253D0
		public string LobTypeName
		{
			get
			{
				return this.fromTypeName;
			}
		}

		// Token: 0x1700A4E7 RID: 42215
		// (get) Token: 0x060202FF RID: 131839 RVA: 0x00B271D8 File Offset: 0x00B253D8
		public string BdcTypeName
		{
			get
			{
				return this.toTypeName;
			}
		}

		// Token: 0x1700A4E8 RID: 42216
		// (get) Token: 0x06020300 RID: 131840 RVA: 0x00B271E0 File Offset: 0x00B253E0
		public string LobLocale
		{
			get
			{
				return this.fromCultureName;
			}
		}

		// Token: 0x06020301 RID: 131841 RVA: 0x00B271E8 File Offset: 0x00B253E8
		internal override void Initialize(ILobSystemStruct lobSystemStruct)
		{
			Exception ex = null;
			try
			{
				this.from = DotNetTypeReflector.Instance.ResolveDotNetType(this.fromTypeName, lobSystemStruct);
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
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeInterpretation_InvalidType"), new object[] { this.fromTypeName }), ex);
			}
			try
			{
				this.to = Type.GetType(this.toTypeName.Replace(" ", ""), true);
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
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeInterpretation_InvalidType"), new object[] { this.toTypeName }), ex);
			}
			if (this.from == typeof(string) && this.to == typeof(Guid))
			{
				this.specialCase = 1;
			}
			else if (this.from == typeof(Guid) && this.to == typeof(string))
			{
				this.specialCase = -1;
			}
			else if (this.from == typeof(string) && this.to == typeof(Guid?))
			{
				this.specialCase = 2;
			}
			else if (this.from == typeof(Guid?) && this.to == typeof(string))
			{
				this.specialCase = -2;
			}
			else if (this.from == typeof(string) && this.to.IsEnum)
			{
				this.specialCase = 3;
			}
			else if (this.from.IsEnum && this.to == typeof(string))
			{
				this.specialCase = -3;
			}
			else if (this.from == typeof(string) && this.to == typeof(DateTime?))
			{
				this.specialCase = 4;
			}
			else if (this.from == typeof(DateTime?) && this.to == typeof(string))
			{
				this.specialCase = -4;
			}
			else if (this.from == typeof(string) && this.to == typeof(DateTime))
			{
				this.specialCase = 5;
			}
			else if (this.from == typeof(DateTime) && this.to == typeof(string))
			{
				this.specialCase = -5;
			}
			else if (this.from == typeof(string) && this.to == typeof(Uri))
			{
				this.specialCase = 6;
			}
			else if (this.from == typeof(Uri) && this.to == typeof(string))
			{
				this.specialCase = -6;
			}
			else if (this.from == typeof(DateTime) && this.to == typeof(DateTimeOffset))
			{
				this.specialCase = 7;
			}
			else if (this.from == typeof(DateTimeOffset) && this.to == typeof(DateTime))
			{
				this.specialCase = -7;
			}
			else if (this.from == typeof(DateTime?) && this.to == typeof(DateTimeOffset?))
			{
				this.specialCase = 8;
			}
			else if (this.from == typeof(DateTimeOffset?) && this.to == typeof(DateTime?))
			{
				this.specialCase = -8;
			}
			this.toNullable = this.to.IsGenericType && this.to.GetGenericTypeDefinition() == typeof(Nullable<>);
			this.fromNullable = this.from.IsGenericType && this.from.GetGenericTypeDefinition() == typeof(Nullable<>);
			if (this.toNullable)
			{
				this.toNullableArgument = this.to.GetGenericArguments()[0];
			}
			if (this.fromNullable)
			{
				this.fromNullableArgument = this.from.GetGenericArguments()[0];
			}
			if (this.fromCulture == null)
			{
				if (!string.IsNullOrEmpty(this.fromCultureName))
				{
					this.fromCulture = CultureInfo.GetCultureInfo(this.fromCultureName);
					return;
				}
				this.fromCulture = CultureInfo.CurrentCulture;
			}
		}

		// Token: 0x06020302 RID: 131842 RVA: 0x00B27788 File Offset: 0x00B25988
		private bool HandleSpecialCase(int specialCaseNumber, ref object value, Type target, CultureInfo cultureToUse)
		{
			switch (specialCaseNumber)
			{
			case -8:
			{
				DateTimeOffset? dateTimeOffset = (DateTimeOffset?)value;
				if (dateTimeOffset != null)
				{
					DateTime dateTime = TypeConversion.ConvertFromDateTimeOffset(dateTimeOffset.Value);
					value = new DateTime?(dateTime);
					return true;
				}
				return true;
			}
			case -7:
				if (value != null)
				{
					value = TypeConversion.ConvertFromDateTimeOffset((DateTimeOffset)value);
					return true;
				}
				return true;
			case -6:
				if (value != null)
				{
					value = ((Uri)value).ToString();
					return true;
				}
				return true;
			case -5:
				value = ((DateTime)value).ToString("u", cultureToUse);
				return true;
			case -4:
				if (value != null)
				{
					value = ((DateTime?)value).Value.ToString("u", cultureToUse);
					return true;
				}
				return true;
			case -3:
				value = Enum.GetName(target, value);
				return true;
			case -2:
				if (value != null)
				{
					value = ((Guid?)value).Value.ToString(null, cultureToUse);
					return true;
				}
				return true;
			case -1:
				value = ((Guid)value).ToString(null, cultureToUse);
				return true;
			case 1:
				value = new Guid((string)value);
				return true;
			case 2:
				if (value != null)
				{
					value = new Guid((string)value);
					return true;
				}
				return true;
			case 3:
				value = Enum.Parse(target, (string)value);
				return true;
			case 4:
				if (value != null)
				{
					value = DateTime.Parse((string)value, cultureToUse, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
					return true;
				}
				return true;
			case 5:
				value = DateTime.Parse((string)value, cultureToUse, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
				return true;
			case 6:
			{
				if (value == null)
				{
					return true;
				}
				string text = (string)value;
				if (text.Length > 0)
				{
					value = new Uri(text);
					return true;
				}
				value = null;
				return true;
			}
			case 7:
				if (value != null)
				{
					value = new DateTimeOffset((DateTime)value);
					return true;
				}
				return true;
			case 8:
			{
				DateTime? dateTime2 = (DateTime?)value;
				if (dateTime2 != null)
				{
					value = new DateTimeOffset?(dateTime2.Value);
					return true;
				}
				return true;
			}
			}
			return false;
		}

		// Token: 0x06020303 RID: 131843 RVA: 0x00B279EC File Offset: 0x00B25BEC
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

		// Token: 0x06020304 RID: 131844 RVA: 0x00B27A4E File Offset: 0x00B25C4E
		private static bool IsTypeAffectedByCulture(Type type)
		{
			return type == typeof(string);
		}

		// Token: 0x06020305 RID: 131845 RVA: 0x00B27A60 File Offset: 0x00B25C60
		internal override void Apply(ref object value)
		{
			CultureInfo cultureInfo;
			if (TypeConversion.IsTypeAffectedByCulture(this.from))
			{
				cultureInfo = this.fromCulture;
			}
			else if (TypeConversion.IsTypeAffectedByCulture(this.to))
			{
				cultureInfo = CultureInfo.CurrentCulture;
			}
			else
			{
				cultureInfo = CultureInfo.InvariantCulture;
			}
			if (!this.HandleSpecialCase(this.specialCase, ref value, (this.specialCase > 0) ? this.to : this.from, cultureInfo))
			{
				if (this.toNullable)
				{
					if (value == null)
					{
						return;
					}
					string text = value as string;
					if (text != null && text.Length == 0)
					{
						value = null;
						return;
					}
					value = Convert.ChangeType(value, this.toNullableArgument, cultureInfo);
					value = Activator.CreateInstance(this.to, new object[] { value });
					return;
				}
				else
				{
					value = Convert.ChangeType(value, this.to, cultureInfo);
				}
			}
		}

		// Token: 0x06020306 RID: 131846 RVA: 0x00B27B24 File Offset: 0x00B25D24
		internal override void ReverseApply(ref object value)
		{
			CultureInfo cultureInfo;
			if (TypeConversion.IsTypeAffectedByCulture(this.to))
			{
				cultureInfo = CultureInfo.CurrentCulture;
			}
			else if (TypeConversion.IsTypeAffectedByCulture(this.from))
			{
				cultureInfo = this.fromCulture;
			}
			else
			{
				cultureInfo = CultureInfo.InvariantCulture;
			}
			if (!this.HandleSpecialCase(-this.specialCase, ref value, (this.specialCase > 0) ? this.to : this.from, cultureInfo))
			{
				if (this.fromNullable)
				{
					if (value == null)
					{
						return;
					}
					string text = value as string;
					if (text != null && text.Length == 0)
					{
						value = null;
						return;
					}
					value = Convert.ChangeType(value, this.fromNullableArgument, cultureInfo);
					value = Activator.CreateInstance(this.from, new object[] { value });
					return;
				}
				else
				{
					value = Convert.ChangeType(value, this.from, cultureInfo);
				}
			}
		}

		// Token: 0x06020307 RID: 131847 RVA: 0x00B27BE9 File Offset: 0x00B25DE9
		internal override void ApplyToType(ref Type type)
		{
			type = this.to;
		}

		// Token: 0x06020308 RID: 131848 RVA: 0x00B27BF3 File Offset: 0x00B25DF3
		internal override void ApplyToTypeName(ref string typeName)
		{
			typeName = this.toTypeName.Trim().Replace(" ", "");
		}

		// Token: 0x06020309 RID: 131849 RVA: 0x00B27C11 File Offset: 0x00B25E11
		internal override bool CanApplyToType(Type type)
		{
			return type == this.from;
		}

		// Token: 0x0602030A RID: 131850 RVA: 0x00B27C20 File Offset: 0x00B25E20
		internal static InterpretedRule SpecificDeserialization(string serialized)
		{
			IList<string> list = Util.Split('\t', serialized);
			IList<string> list2 = list[1].Split(new char[] { '\n' }, StringSplitOptions.None);
			return new TypeConversion(list[0], list2[0], list2[1]);
		}

		// Token: 0x0602030B RID: 131851 RVA: 0x00B27C6C File Offset: 0x00B25E6C
		internal override string SpecificSerialization()
		{
			return string.Format(CultureInfo.CurrentCulture, "{0}\t{1}\n{2}", new object[]
			{
				this.fromTypeName,
				this.toTypeName,
				this.fromCultureName ?? ""
			});
		}

		// Token: 0x1700A4E9 RID: 42217
		// (get) Token: 0x0602030C RID: 131852 RVA: 0x00B27CB4 File Offset: 0x00B25EB4
		internal override char TypeCode
		{
			get
			{
				return 'T';
			}
		}

		// Token: 0x1700A4EA RID: 42218
		// (get) Token: 0x0602030D RID: 131853 RVA: 0x00B27CB8 File Offset: 0x00B25EB8
		internal override string RuleName
		{
			get
			{
				return "ConvertType";
			}
		}

		// Token: 0x0401A4D0 RID: 107728
		private Type from;

		// Token: 0x0401A4D1 RID: 107729
		private Type to;

		// Token: 0x0401A4D2 RID: 107730
		private Type toNullableArgument;

		// Token: 0x0401A4D3 RID: 107731
		private Type fromNullableArgument;

		// Token: 0x0401A4D4 RID: 107732
		private string fromTypeName;

		// Token: 0x0401A4D5 RID: 107733
		private string toTypeName;

		// Token: 0x0401A4D6 RID: 107734
		private bool toNullable;

		// Token: 0x0401A4D7 RID: 107735
		private bool fromNullable;

		// Token: 0x0401A4D8 RID: 107736
		private CultureInfo fromCulture;

		// Token: 0x0401A4D9 RID: 107737
		private string fromCultureName;

		// Token: 0x0401A4DA RID: 107738
		private int specialCase;
	}
}
