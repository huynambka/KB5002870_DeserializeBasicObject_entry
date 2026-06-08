using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.Services.WebService;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Linq;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Services.MossHost;

internal class MossListDataProvider : IExternalDataLink, IDisposable
{
	private class ListField : IField
	{
		private SPField m_field;

		private string m_alias;

		private uint m_lcid;

		public string Name
		{
			get
			{
				if (!string.IsNullOrEmpty(m_alias))
				{
					return m_alias;
				}
				return MossListCsdlWriter.GetFieldNameFromSPField(m_field);
			}
		}

		public Type Type => TypeFromSPField(m_field);

		public uint LCID => m_lcid;

		public SPField SPField => m_field;

		public ListField(SPField field, string alias, uint lcid)
		{
			m_field = field;
			m_alias = alias;
			m_lcid = lcid;
		}
	}

	private class MossListDataQuery : IExternalDataQuery
	{
		private IQueryable m_listItems;

		private Type m_itemType;

		private ListField[] m_fields;

		private Expression m_where;

		private OrderByExpressionInfo[] m_orderBys;

		private string m_baseDocLibUrl;

		private int m_maxRows;

		public MossListDataQuery(IQueryable listItems, Type itemType, IList<SPField> fields, string baseDocLibUrl, int maxRows, QueryInfo queryInfo)
		{
			m_listItems = listItems;
			m_itemType = itemType;
			m_where = queryInfo.Where;
			m_orderBys = queryInfo.OrderBys.ToArray();
			m_baseDocLibUrl = baseDocLibUrl;
			m_maxRows = maxRows;
			Dictionary<string, string> namesAliases = new Dictionary<string, string>();
			IEnumerable<string> projectedColumnNames = queryInfo.ProjectedColumns.Select(delegate(ProjectedColumnInfo column)
			{
				namesAliases[column.Name] = column.Alias;
				return column.Name;
			});
			bool projectAll = projectedColumnNames.FirstOrDefault((string name) => name == "*") != null;
			uint? lcid = null;
			m_fields = fields.Where((SPField field) => projectAll || projectedColumnNames.Contains(MossListCsdlWriter.GetFieldNameFromSPField(field))).Select(delegate(SPField field)
			{
				if (!lcid.HasValue)
				{
					ref uint? reference = ref lcid;
					reference = field.ParentList.ParentWeb.Language;
				}
				string fieldNameFromSPField = MossListCsdlWriter.GetFieldNameFromSPField(field);
				return new ListField(field, namesAliases.ContainsKey(fieldNameFromSPField) ? namesAliases[fieldNameFromSPField] : null, lcid.Value);
			}).ToArray();
		}

		IEnumerable<IField> IExternalDataQuery.GetQuerySchema()
		{
			return m_fields;
		}

		IEnumerable<object[]> IExternalDataQuery.GetRows()
		{
			Expression selectExpression = m_listItems.Expression;
			if (m_where != null)
			{
				selectExpression = Expression.Call(typeof(Queryable), "Where", new Type[1] { m_itemType }, m_listItems.Expression, m_where);
			}
			bool fFirst = true;
			OrderByExpressionInfo[] orderBys = m_orderBys;
			foreach (OrderByExpressionInfo orderByExpressionInfo in orderBys)
			{
				string text = (fFirst ? "OrderBy" : "ThenBy");
				if (orderByExpressionInfo.Descending)
				{
					text += "Descending";
				}
				selectExpression = Expression.Call(typeof(Queryable), text, new Type[2] { m_itemType, orderByExpressionInfo.Type }, selectExpression, orderByExpressionInfo.Expression);
				fFirst = false;
			}
			selectExpression = Expression.Call(typeof(Queryable), "Take", new Type[1] { m_itemType }, selectExpression, Expression.Constant(m_maxRows));
			IQueryable rowQueryable = m_listItems.Provider.CreateQuery(selectExpression);
			foreach (MossListItem listItem in rowQueryable)
			{
				yield return ConvertListItemToDataRow(listItem);
			}
		}

		public object[] ConvertListItemToDataRow(MossListItem item)
		{
			if (item == null)
			{
				throw new InvalidOperationException();
			}
			return m_fields.Select(delegate(ListField field)
			{
				PropertyInfo property = m_itemType.GetProperty(field.SPField.InternalName);
				return ConvertSPFieldValueToData(m_baseDocLibUrl, field.SPField, property.GetValue(item, null));
			}).ToArray();
		}
	}

	private class DataContextLogWriter : TextWriter
	{
		public override System.Text.Encoding Encoding => System.Text.Encoding.Unicode;

		public DataContextLogWriter()
			: base(CultureInfo.InvariantCulture)
		{
		}

		public override void Write(string log)
		{
			if (!string.IsNullOrEmpty(log))
			{
				ULS.SendTraceTag(2430424u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "SPLinq CAML query: {0}", log);
			}
		}

		public override void WriteLine(string log)
		{
			Write(log);
		}
	}

	private const string False = "FALSE";

	private IQueryable m_listItems;

	private IList<SPField> m_fields;

	private static ModuleBuilder s_itemModuleBuilder = CreateModuleBuilder();

	private Type m_itemType;

	private SafeSPSite m_site;

	private SafeSPWeb m_web;

	private string m_baseDocLibUrl;

	private static ConstructorInfo s_colAttrConstructor = typeof(ColumnAttribute).GetConstructor(Type.EmptyTypes);

	private static PropertyInfo s_colAttrName = typeof(ColumnAttribute).GetProperty("Name");

	private static PropertyInfo s_colAttrStorage = typeof(ColumnAttribute).GetProperty("Storage");

	private static PropertyInfo s_colAttrFieldType = typeof(ColumnAttribute).GetProperty("FieldType");

	private static PropertyInfo s_colAttrIsLookupValue = typeof(ColumnAttribute).GetProperty("IsLookupValue");

	private static PropertyInfo s_colAttrReadOnly = typeof(ColumnAttribute).GetProperty("ReadOnly");

	private static PropertyInfo s_colAttrIsCalculated = typeof(ColumnAttribute).GetProperty("IsCalculated");

	private static PropertyInfo[] s_itemPropertyAttributes = new PropertyInfo[6] { s_colAttrName, s_colAttrStorage, s_colAttrFieldType, s_colAttrIsLookupValue, s_colAttrReadOnly, s_colAttrIsCalculated };

	private static ModuleBuilder ItemModuleBuilder => s_itemModuleBuilder;

	public int FieldCount => m_fields.Count;

	public Type ItemType => m_itemType;

	public void Dispose()
	{
		if (m_web != null)
		{
			m_web.Dispose();
			m_web = null;
		}
		if (m_site != null)
		{
			m_site.Dispose();
			m_site = null;
		}
	}

	private static ModuleBuilder CreateModuleBuilder()
	{
		AssemblyName assemblyName = new AssemblyName();
		assemblyName.Name = "listItemAssembly_" + Guid.NewGuid().ToString("N");
		AssemblyBuilder assemblyBuilder = Thread.GetDomain().DefineDynamicAssembly(assemblyName, AssemblyBuilderAccess.Run);
		return assemblyBuilder.DefineDynamicModule("mod");
	}

	public MossListDataProvider(Application app, string siteUrl, string listName, out CultureInfo listCulture)
	{
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected O, but got Unknown
		m_site = SharePointHelperMethods.GetSite(siteUrl, null);
		m_web = m_site.OpenWeb();
		if (m_web.UICulture.LCID != app.Culture.LCID)
		{
			ULS.SendTraceTag(2446152u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "Rejecting SharePoint list query because the target list uses a different culture. App lcid: {0}. Target list web lcid: {1}.", app.Culture.LCID, m_web.UICulture.LCID);
			throw new AccessWebServiceException(AccessServerMessageId.ExternalData_IncompatableCulture);
		}
		ULS.SendTraceTag(4071560u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "Target list culture matches app culture. List Culture - {0}.", m_web.UICulture.Name);
		listCulture = m_web.UICulture;
		SPList val = null;
		val = ((!listName.Equals(MossListCsdlWriter.UserInfoListName, StringComparison.OrdinalIgnoreCase)) ? m_web.Lists.TryGetList(listName) : m_web.SiteUserInfoList);
		if (val == null)
		{
			ULS.SendTraceTag(1418771u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "MossListDataProvider: Unable to find list '{0}' under site '{1}'", listName, siteUrl);
			throw new AccessWebServiceException(AccessServerMessageId.ExternalData_InvalidSource);
		}
		m_baseDocLibUrl = val.RootFolder.ServerRelativeUrl;
		m_fields = GetFields(val);
		DataContext val2 = new DataContext(siteUrl, true);
		try
		{
			val2.ObjectTrackingEnabled = false;
			val2.Log = new DataContextLogWriter();
			m_itemType = GetItemType(m_fields);
			if (m_itemType != null)
			{
				MethodInfo method = ((object)val2).GetType().GetMethod("GetList");
				method = method.MakeGenericMethod(m_itemType);
				m_listItems = (IQueryable)method.Invoke(val2, new object[1] { val.Title });
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private static List<SPField> GetFields(SPList list)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		List<SPField> list2 = new List<SPField>();
		foreach (SPField item in (SPBaseCollection)list.Fields)
		{
			SPField val = item;
			bool flag = ShouldSkip(val);
			bool flag2 = MossListCsdlWriter.IsSupportedField(val);
			ULS.SendTraceTag(4544584u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "MossListDataProvider : Field Title = '{0}', Internal Name = '{1}', shouldSkip = '{2}', IsSupported = '{3}'", val.Title, val.InternalName, flag, flag2);
			if (!flag && flag2)
			{
				list2.Add(val);
			}
		}
		return list2;
	}

	private static bool ShouldSkip(SPField field)
	{
		HashSet<Guid> hashSet = new HashSet<Guid>();
		hashSet.Add(SPBuiltInFieldId.AppAuthor);
		HashSet<Guid> hashSet2 = hashSet;
		return hashSet2.Contains(field.Id);
	}

	public IEnumerable<IField> GetLinkSchema()
	{
		uint? lcid = null;
		foreach (SPField field in m_fields)
		{
			if (!lcid.HasValue)
			{
				lcid = field.ParentList.ParentWeb.Language;
			}
			yield return new ListField(field, null, lcid.Value);
		}
	}

	public IExternalDataQuery ExecuteQuery(QueryInfo queryInfo, int maxRows)
	{
		return new MossListDataQuery(m_listItems, m_itemType, m_fields, m_baseDocLibUrl, maxRows, queryInfo);
	}

	public string GetPropertyNameFromColumn(string columnName)
	{
		SPField val = m_fields.FirstOrDefault((SPField fld) => MossListCsdlWriter.GetFieldNameFromSPField(fld).Equals(columnName, StringComparison.OrdinalIgnoreCase));
		if (val != null)
		{
			return val.InternalName;
		}
		return null;
	}

	private static Type GetItemType(IEnumerable<SPField> fields)
	{
		TypeBuilder typeBuilder = ItemModuleBuilder.DefineType("Item_" + Guid.NewGuid().ToString("N"), TypeAttributes.Public, typeof(MossListItem));
		foreach (SPField field in fields)
		{
			BuildItemFieldProperty(typeBuilder, field);
		}
		return typeBuilder.CreateType();
	}

	private static void BuildItemFieldProperty(TypeBuilder itemTypeBuilder, SPField field)
	{
		Type type = MakeNullableType(TypeFromSPField(field));
		string fieldName = "_" + field.InternalName;
		FieldBuilder field2 = itemTypeBuilder.DefineField(fieldName, type, FieldAttributes.Private);
		PropertyBuilder propertyBuilder = itemTypeBuilder.DefineProperty(field.InternalName, PropertyAttributes.None, type, null);
		propertyBuilder.SetCustomAttribute(ItemPropertyCustomAttributes(field, fieldName));
		MethodBuilder methodBuilder = itemTypeBuilder.DefineMethod("get_" + field.InternalName, MethodAttributes.Public | MethodAttributes.HideBySig | MethodAttributes.SpecialName, type, Type.EmptyTypes);
		ILGenerator iLGenerator = methodBuilder.GetILGenerator();
		iLGenerator.Emit(OpCodes.Ldarg_0);
		iLGenerator.Emit(OpCodes.Ldfld, field2);
		iLGenerator.Emit(OpCodes.Ret);
		MethodBuilder methodBuilder2 = itemTypeBuilder.DefineMethod("set_" + field.InternalName, MethodAttributes.Public | MethodAttributes.HideBySig | MethodAttributes.SpecialName, null, new Type[1] { type });
		ILGenerator iLGenerator2 = methodBuilder2.GetILGenerator();
		iLGenerator2.Emit(OpCodes.Ldarg_0);
		iLGenerator2.Emit(OpCodes.Ldarg_1);
		iLGenerator2.Emit(OpCodes.Stfld, field2);
		iLGenerator2.Emit(OpCodes.Ret);
		propertyBuilder.SetGetMethod(methodBuilder);
		propertyBuilder.SetSetMethod(methodBuilder2);
	}

	private static CustomAttributeBuilder ItemPropertyCustomAttributes(SPField field, string fieldName)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		SPFieldType realSPFieldType = MossListCsdlWriter.GetRealSPFieldType(field);
		object[] propertyValues = new object[6]
		{
			field.InternalName,
			fieldName,
			((object)realSPFieldType).ToString(),
			(int)realSPFieldType == 7 || (int)realSPFieldType == 20,
			true,
			(int)field.Type == 17
		};
		return new CustomAttributeBuilder(s_colAttrConstructor, new object[0], s_itemPropertyAttributes, propertyValues);
	}

	private static Type TypeFromSPField(SPField field)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected I4, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected I4, but got Unknown
		SPFieldType realSPFieldType = MossListCsdlWriter.GetRealSPFieldType(field);
		SPFieldType val = realSPFieldType;
		switch (val - 1)
		{
		default:
			switch (val - 18)
			{
			case 2:
				break;
			default:
				goto end_IL_000c;
			}
			goto case 6;
		case 8:
		case 9:
			return typeof(double);
		case 0:
		case 4:
			return typeof(int);
		case 3:
			return typeof(DateTime);
		case 7:
			return typeof(bool);
		case 6:
			if (!((SPFieldLookup)field).AllowMultipleValues)
			{
				return typeof(string);
			}
			return typeof(string[]);
		case 14:
			return typeof(string[]);
		case 1:
		case 2:
		case 5:
		case 10:
		case 11:
		case 12:
		case 13:
			break;
			end_IL_000c:
			break;
		}
		return typeof(string);
	}

	private static Type MakeNullableType(Type type)
	{
		if (type.IsValueType)
		{
			type = typeof(Nullable<>).MakeGenericType(type);
		}
		return type;
	}

	private static string MultiChoiceValFromStrings(string[] values)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPFieldMultiChoiceValue val = new SPFieldMultiChoiceValue();
		foreach (string text in values)
		{
			val.Add(text);
		}
		return ((object)val).ToString();
	}

	private static object ConvertSPFieldValueToData(string baseUrl, SPField field, object value)
	{
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected I4, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Invalid comparison between Unknown and I4
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (value == null)
		{
			return null;
		}
		try
		{
			SPFieldType realSPFieldType = MossListCsdlWriter.GetRealSPFieldType(field);
			SPFieldType val = realSPFieldType;
			switch (val - 1)
			{
			case 8:
			case 9:
				return (double?)value;
			case 0:
			case 4:
				return (int?)value;
			case 3:
				return (DateTime?)value;
			case 7:
				return (bool?)value;
			case 6:
			case 14:
			case 19:
				if ((int)realSPFieldType != 15 && !((SPFieldLookup)field).AllowMultipleValues)
				{
					return value.ToString();
				}
				return MultiChoiceValFromStrings((string[])value);
			case 10:
			{
				SPFieldUrlValue val3 = new SPFieldUrlValue((string)value);
				return val3.Description + '#' + val3.Url;
			}
			case 17:
				return string.Format(CultureInfo.InvariantCulture, "{0}#{1}/{0}", new object[2]
				{
					(string)value,
					baseUrl
				});
			default:
			{
				SPFieldMultiLineText val2 = (SPFieldMultiLineText)(object)((field is SPFieldMultiLineText) ? field : null);
				return (val2 != null && val2.RichText) ? SPHttpUtility.ConvertSimpleHtmlToText(value.ToString(), -1) : value.ToString();
			}
			}
		}
		catch (InvalidCastException)
		{
			ULS.SendTraceTag(1069889u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Unexpected, "Could not coerce SPField type {0}. Value: {1}", ((object)field.Type).ToString(), value);
			return null;
		}
	}
}
