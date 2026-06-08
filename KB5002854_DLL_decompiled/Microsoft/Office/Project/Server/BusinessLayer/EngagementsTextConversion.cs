using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility.JsGrid;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class EngagementsTextConversion
{
	private IPlatformContext _context;

	private ResourceRequests.WorkUnits _scaleUnits;

	private TextConverter _fallbackTextConv;

	private Dictionary<Guid, TextConverter> _textConverters;

	private Dictionary<Guid, DataRow> _projectTextConversionInfo;

	internal TextConverter FallbackTextConv => _fallbackTextConv;

	internal Dictionary<Guid, DataRow> ProjectTextConversionInfo
	{
		get
		{
			return _projectTextConversionInfo;
		}
		set
		{
			_projectTextConversionInfo = value;
		}
	}

	internal EngagementsTextConversion(IPlatformContext context, TextConverter fallback, ResourceRequests.WorkUnits scaleUnits)
	{
		_context = context;
		_scaleUnits = scaleUnits;
		_fallbackTextConv = fallback;
		_projectTextConversionInfo = new Dictionary<Guid, DataRow>();
		_textConverters = new Dictionary<Guid, TextConverter>();
	}

	internal TextConverter GetTextConverterForProject(Guid projectUid)
	{
		TextConverter textConverter;
		if (_textConverters.ContainsKey(projectUid))
		{
			textConverter = _textConverters[projectUid];
		}
		else
		{
			DataRow dataRow = null;
			if (_projectTextConversionInfo.ContainsKey(projectUid))
			{
				dataRow = _projectTextConversionInfo[projectUid];
			}
			if (dataRow == null)
			{
				using DataSet dataSet = _context.Dal.Operational.Project.GetProjectData(projectUid, Guid.Empty, ProjectDataType.Project);
				if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					dataRow = dataSet.Tables[0].Rows[0];
				}
			}
			textConverter = MakeTextConverter(projectUid, _scaleUnits, dataRow);
			_textConverters.Add(projectUid, textConverter);
		}
		return textConverter;
	}

	internal void GetTextConversionInfo(DataSet ds)
	{
		List<Guid> allProjectUids = new List<Guid>();
		if (ds != null)
		{
			foreach (DataTable table in ds.Tables)
			{
				if (table.Columns.Contains("PROJ_UID"))
				{
					table.AsEnumerable().Apply(delegate(DataRow row)
					{
						allProjectUids.Add(row.Field<Guid>("PROJ_UID"));
					});
				}
			}
		}
		GetTextConversionInfo(allProjectUids);
	}

	internal void GetTextConversionInfo(List<Guid> projectUids)
	{
		List<Guid> neededProjectUids = new List<Guid>();
		projectUids.AsEnumerable().Apply(delegate(Guid projUid)
		{
			if (!_projectTextConversionInfo.ContainsKey(projUid))
			{
				neededProjectUids.Add(projUid);
			}
		});
		if (neededProjectUids.Count > 0)
		{
			DataSet projectDataForTextConverter = _context.Dal.Project.GetProjectDataForTextConverter(neededProjectUids.ToSet());
			projectDataForTextConverter.Tables[0].AsEnumerable().Apply(delegate(DataRow row)
			{
				_projectTextConversionInfo.Add(row.Field<Guid>("PROJ_UID"), row);
			});
		}
	}

	internal PJTextConvGenerator CreateTextConvGenerator(IDictionary<Guid, Engagement.EngagementClientDataInfo> egmtInfoDict)
	{
		if (_fallbackTextConv == null)
		{
			_fallbackTextConv = CreateFallbackTextConverter(_context, _scaleUnits);
			_fallbackTextConv.Date.DefaultFormat = DateFormatType.ShortDate;
		}
		List<Guid> projectUids = new List<Guid>();
		egmtInfoDict.Keys.AsEnumerable().Apply(delegate(Guid egmt)
		{
			projectUids.Add(egmtInfoDict[egmt].ProjectUid);
		});
		GetTextConversionInfo(projectUids);
		return delegate(Guid? recordKey)
		{
			if (!egmtInfoDict.TryGetValue(recordKey.Value, out var value))
			{
				return _fallbackTextConv;
			}
			Guid projectUid = value.ProjectUid;
			return _textConverters.ContainsKey(projectUid) ? _textConverters[projectUid] : GetTextConverterForProject(projectUid);
		};
	}

	private TextConverter MakeTextConverter(Guid ProjUid, ResourceRequests.WorkUnits scaleUnits, DataRow projectRow)
	{
		TextConverter textConverter = new TextConverter(_context);
		if (_fallbackTextConv != null)
		{
			textConverter.Work.DefaultFormat = _fallbackTextConv.Work.DefaultFormat;
			textConverter.Duration.DefaultFormat = _fallbackTextConv.Duration.DefaultFormat;
			textConverter.Date.DefaultFormat = _fallbackTextConv.Date.DefaultFormat;
		}
		TextConvInit.ConfigureTextConverterFromProjectDataRow(textConverter, projectRow);
		textConverter.Duration.DefaultFormat = ((scaleUnits == ResourceRequests.WorkUnits.Hours) ? DurationFormatType.Hours : DurationFormatType.Days);
		textConverter.Work.DefaultFormat = ((scaleUnits == ResourceRequests.WorkUnits.Days) ? WorkFormatType.Days : WorkFormatType.Hours);
		textConverter.Cost.MultiplierEnabled = false;
		return textConverter;
	}

	internal string LocalizeStartDate(DataRow row, object value)
	{
		TextConverter textConverter = new TextConverter(_context);
		DateTime? dateTime = value as DateTime?;
		if (!dateTime.HasValue)
		{
			return string.Empty;
		}
		return textConverter.Date.ToString(dateTime.Value.Date, DateFormatType.ShortDate);
	}

	internal string LocalizeFinishDate(DataRow row, object value)
	{
		TextConverter textConverter = new TextConverter(_context);
		DateTime? dateTime = value as DateTime?;
		if (dateTime.HasValue)
		{
			if (!(dateTime.Value == dateTime.Value.Date))
			{
				return textConverter.Date.ToString(dateTime.Value.Date, DateFormatType.ShortDate);
			}
			return textConverter.Date.ToString(dateTime.Value.Date.AddDays(-1.0), DateFormatType.ShortDate);
		}
		return string.Empty;
	}

	internal static TextConverter CreateFallbackTextConverter(IPlatformContext context, ResourceRequests.WorkUnits workUnits)
	{
		TextConverter textConverter = new TextConverter(context);
		string serverCurrency = new Admin(context).GetServerCurrency();
		DataSet enterpriseProjetCalendarOptions = context.Dal.Operational.Project.GetEnterpriseProjetCalendarOptions();
		if (enterpriseProjetCalendarOptions != null && enterpriseProjetCalendarOptions.Tables.Count > 0 && enterpriseProjetCalendarOptions.Tables[0].Rows.Count > 0)
		{
			DataRow dataRow = enterpriseProjetCalendarOptions.Tables[0].Rows[0];
			if (!dataRow.Table.HasColumn("PROJ_OPT_CURRENCY_CODE"))
			{
				dataRow.Table.Columns.Add("PROJ_OPT_CURRENCY_CODE", typeof(string));
			}
			dataRow["PROJ_OPT_CURRENCY_CODE"] = serverCurrency;
			TextConvInit.ConfigureTextConverterFromProjectDataRow(textConverter, dataRow);
		}
		textConverter.Duration.DefaultFormat = ((workUnits == ResourceRequests.WorkUnits.Hours) ? DurationFormatType.Hours : DurationFormatType.Days);
		textConverter.Work.DefaultFormat = ((workUnits == ResourceRequests.WorkUnits.Days) ? WorkFormatType.Days : WorkFormatType.Hours);
		textConverter.Date.DefaultFormat = DateFormatType.ShortDate;
		return textConverter;
	}
}
