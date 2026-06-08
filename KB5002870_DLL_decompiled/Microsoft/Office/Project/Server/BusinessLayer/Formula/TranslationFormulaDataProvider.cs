using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class TranslationFormulaDataProvider : IFormulaDataProvider, IFieldEvaluator, IParserFormulaDataProvider
{
	internal class HardwiredEnglishCultureProvider : ITextConvCultureProvider
	{
		public CultureInfo LanguageCulture => CultureInfo.GetCultureInfo(1033);

		public CultureInfo LocaleCulture => CultureInfo.GetCultureInfo(1033);
	}

	private IPlatformContext context;

	private ITextConvCultureProvider textConvCultureProvider;

	private TextConverter textConv;

	public TextConverter TextConverter
	{
		get
		{
			if (textConv == null)
			{
				textConv = new TextConverter(textConvCultureProvider);
				textConv.SetCurrency(new Admin(context).GetServerCurrency());
				textConv.Cost.MultiplierEnabled = false;
			}
			return textConv;
		}
	}

	public int DefaultDurationUnits
	{
		get
		{
			throw new NotImplementedException("The method or operation is not implemented.");
		}
	}

	public TranslationFormulaDataProvider(IPlatformContext context)
		: this(context, useRegionalSettings: true)
	{
	}

	public TranslationFormulaDataProvider(IPlatformContext context, bool useRegionalSettings)
	{
		this.context = context;
		object platformContext;
		if (!useRegionalSettings)
		{
			ITextConvCultureProvider textConvCultureProvider = new HardwiredEnglishCultureProvider();
			platformContext = textConvCultureProvider;
		}
		else
		{
			platformContext = context;
		}
		this.textConvCultureProvider = (ITextConvCultureProvider)platformContext;
	}

	public IEnumerable<int> EntityIds()
	{
		throw new NotImplementedException("The method or operation is not implemented.");
	}

	public IEnumerable<int> FormulaFields(int entityId)
	{
		return FormulaFields(entityId, includeNonFormulaGIs: true);
	}

	public IEnumerable<int> FormulaFields(int entityId, bool includeNonFormulaGIs)
	{
		throw new NotImplementedException("The method or operation is not implemented.");
	}

	public FieldType FormulaFieldType(int entityId, int fieldId)
	{
		throw new NotImplementedException("The method or operation is not implemented.");
	}

	public int GetField(int entityId, string name)
	{
		return 1;
	}

	public int GetFieldType(Guid entityUid, string name)
	{
		Guid guid = new Guid("{EBAD93E7-2149-410D-9A39-A8680738329D}");
		Guid guid2 = new Guid("{CECFE271-6660-4ABE-97ED-208D3C71FC18}");
		int lCID = textConvCultureProvider.LocaleCulture.LCID;
		DataSet dataSet = context.Dal.Operational.CustomField.ReadBuiltInFields(lCID, entityUid, name);
		int count = dataSet.Tables[0].Rows.Count;
		if (count == 1)
		{
			return (int)dataSet.Tables[0].Rows[0]["WFIELD_TEXTCONV_TYPE"];
		}
		if (count > 1)
		{
			throw new ParseException("There are two fields named " + name);
		}
		CustomFieldDataSet customFieldDataSet = context.Dal.Operational.CustomField.ReadCustomFields(new string[1] { name });
		if (customFieldDataSet.CustomFields.Rows.Count > 0)
		{
			foreach (CustomFieldDataSet.CustomFieldsRow row in customFieldDataSet.CustomFields.Rows)
			{
				Guid mD_ENT_TYPE_UID = row.MD_ENT_TYPE_UID;
				if (entityUid == mD_ENT_TYPE_UID || (entityUid == guid && mD_ENT_TYPE_UID == guid2) || (entityUid == guid2 && mD_ENT_TYPE_UID == guid))
				{
					return row.MD_PROP_TYPE_ENUM;
				}
			}
		}
		return -1;
	}

	public int GetEntityTypeFromPropId(int propId)
	{
		return -1;
	}

	public Expression GetFormula(int entityId, int fieldId)
	{
		throw new NotImplementedException("The method or operation is not implemented.");
	}

	public void SetData(int entityId, Guid nodeId, int fieldId, object value)
	{
		throw new NotImplementedException("The method or operation is not implemented.");
	}

	public IEnumerable<Guid> FormulaNodes(int entityId)
	{
		throw new NotImplementedException("The method or operation is not implemented.");
	}

	public bool UsesFormula(int entityId, Guid nodeId, int fieldId)
	{
		throw new NotImplementedException("The method or operation is not implemented.");
	}

	public bool UsesSummaryNodes(int entityId)
	{
		throw new NotImplementedException("The method or operation is not implemented.");
	}

	public bool IsSummaryNode(int entityId, Guid nodeId)
	{
		throw new NotImplementedException("The method or operation is not implemented.");
	}

	public Guid GetTopLevelSummaryNode(int entityId)
	{
		throw new NotImplementedException("The method or operation is not implemented.");
	}

	public Guid[] GetChildNodes(int entityId, Guid nodeId)
	{
		throw new NotImplementedException("The method or operation is not implemented.");
	}

	public RollupType GetRollupType(int entityId, int fieldId)
	{
		throw new NotImplementedException("The method or operation is not implemented.");
	}

	public int GetNumDescendants(Guid taskUid)
	{
		throw new NotImplementedException("The method or operation is not implemented.");
	}

	public int GetProjectFirstDayOfWeek()
	{
		throw new NotImplementedException("The method or operation is not implemented.");
	}

	public object GetData(int entityId, Guid nodeId, int fieldId)
	{
		throw new NotImplementedException("The method or operation is not implemented.");
	}

	public BasicCalendar GetCalendar(string name)
	{
		throw new NotImplementedException("The method or operation is not implemented.");
	}

	public BasicCalendar GetBasicStandardCalendar()
	{
		throw new NotImplementedException("The method or operation is not implemented.");
	}

	public IPlatformContext GetPlatformContext()
	{
		throw new NotImplementedException("The method or operation is not implemented.");
	}
}
