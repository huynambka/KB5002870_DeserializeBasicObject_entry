using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class Security : BusinessObject
{
	private struct EffectiveRightsGridColumnInfo
	{
		public string Name;

		public string Title;

		public Type Type;

		public ConversionType ConversionType;

		public int Width;

		public bool ShouldLocalize;

		public bool IsGridFieldOnly;

		public bool IsGroupingRow;
	}

	internal class EffectiveRightsQueryInfo : TableQueryInfo
	{
		public const string QueryInfoName = "EffectiveRights";

		public const string RightMaskPropTypeId = "RightMaskPropType";

		public const string ViewTypePropTypeId = "ViewTypePropType";

		private const string KeyColumnName = "UID";

		private const string ProjectCategoryColumnPrefix = "PROJ_";

		private Security securityBusinessObject;

		private Guid resUid;

		private Guid securityObjectUid;

		private ViewConstants.ViewType viewType;

		private IDictionary<string, EffectiveRightsGridColumnInfo> effectiveRightsGridColumnInfoMap;

		private IEnumerable<GridColumn> gridColumns;

		private IList<LookupTypeItem> viewTypeLookup;

		private IList<LookupTypeItem> rightMaskLookup;

		private IDictionary<ImportantColumn, string> importantColumnNames;

		private IEnumerable<FieldDataElement> fields;

		public Microsoft.Office.Project.Server.Library.Security.EffectiveRightsPermissionType PermissionType { get; private set; }

		public IEnumerable<GridColumn> GridColumns => gridColumns;

		public IList<LookupTypeItem> ViewTypeLookup
		{
			get
			{
				//IL_0028: Unknown result type (might be due to invalid IL or missing references)
				//IL_0032: Expected O, but got Unknown
				//IL_0048: Unknown result type (might be due to invalid IL or missing references)
				//IL_0052: Expected O, but got Unknown
				//IL_0068: Unknown result type (might be due to invalid IL or missing references)
				//IL_0072: Expected O, but got Unknown
				//IL_0088: Unknown result type (might be due to invalid IL or missing references)
				//IL_0092: Expected O, but got Unknown
				//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b2: Expected O, but got Unknown
				//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d2: Expected O, but got Unknown
				//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f2: Expected O, but got Unknown
				//IL_0108: Unknown result type (might be due to invalid IL or missing references)
				//IL_0112: Expected O, but got Unknown
				//IL_0129: Unknown result type (might be due to invalid IL or missing references)
				//IL_0133: Expected O, but got Unknown
				//IL_014a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0154: Expected O, but got Unknown
				//IL_016b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0175: Expected O, but got Unknown
				//IL_018c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0196: Expected O, but got Unknown
				//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
				//IL_01b7: Expected O, but got Unknown
				if (viewTypeLookup == null)
				{
					viewTypeLookup = new List<LookupTypeItem>
					{
						new LookupTypeItem((object)ViewConstants.ViewType.PROJECT, PSResourceManager.PSI.GetString("ADMIN_VIEWSMAIN_VIEW_TYPE_PROJECT")),
						new LookupTypeItem((object)ViewConstants.ViewType.PORTFOLIO, PSResourceManager.PSI.GetString("ADMIN_VIEWSMAIN_VIEW_TYPE_PROJECT_CENTER")),
						new LookupTypeItem((object)ViewConstants.ViewType.RESOURCEASSN, PSResourceManager.PSI.GetString("ADMIN_VIEWSMAIN_VIEW_TYPE_ASSIGNMENT")),
						new LookupTypeItem((object)ViewConstants.ViewType.RESCENTER, PSResourceManager.PSI.GetString("ADMIN_VIEWSMAIN_VIEW_TYPE_RESOURCE_CENTER")),
						new LookupTypeItem((object)ViewConstants.ViewType.MYWORK, PSResourceManager.PSI.GetString("ADMIN_VIEWSMAIN_VIEW_TYPE_MY_WORK")),
						new LookupTypeItem((object)ViewConstants.ViewType.RESPLAN, PSResourceManager.PSI.GetString("ADMIN_VIEWSMAIN_VIEW_TYPE_RESOURCE_PLANS")),
						new LookupTypeItem((object)ViewConstants.ViewType.RESTEAM, PSResourceManager.PSI.GetString("ADMIN_VIEWSMAIN_VIEW_TYPE_TEAM_ASSIGNMENTS")),
						new LookupTypeItem((object)ViewConstants.ViewType.BUILDTEAM, PSResourceManager.PSI.GetString("ADMIN_VIEWSMAIN_VIEW_TYPE_TEAM_BUILDER")),
						new LookupTypeItem((object)ViewConstants.ViewType.TIMESHEET, PSResourceManager.PSI.GetString("ADMIN_VIEWSMAIN_VIEW_TYPE_TIMESHEET")),
						new LookupTypeItem((object)ViewConstants.ViewType.ANALYSIS, PSResourceManager.PSI.GetString("ADMIN_VIEWSMAIN_VIEW_TYPE_ANALYSIS")),
						new LookupTypeItem((object)ViewConstants.ViewType.ANALYSIS_PROJECT_SELECTION, PSResourceManager.PSI.GetString("ADMIN_VIEWSMAIN_VIEW_TYPE_ANALYSIS_PROJECT_SELECTION")),
						new LookupTypeItem((object)ViewConstants.ViewType.ENGAGEMENT, PSResourceManager.PSI.GetString("ADMIN_VIEWSMAIN_VIEW_TYPE_RESOURCE_REQUESTS")),
						new LookupTypeItem((object)ViewConstants.ViewType.PROJECTENGAGEMENT, PSResourceManager.PSI.GetString("ADMIN_VIEWSMAIN_VIEW_TYPE_PROJECT_ENGAGEMENT"))
					};
				}
				return viewTypeLookup;
			}
		}

		public IList<LookupTypeItem> RightMaskLookup
		{
			get
			{
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0044: Expected O, but got Unknown
				//IL_0071: Unknown result type (might be due to invalid IL or missing references)
				//IL_0077: Expected O, but got Unknown
				//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ab: Expected O, but got Unknown
				string pwaImagePath = PsSharePointUtils.GetPwaImagePath(base.Context.Site);
				if (rightMaskLookup == null)
				{
					List<LookupTypeItem> list = new List<LookupTypeItem>();
					LookupTypeItem val = new LookupTypeItem((object)Microsoft.Office.Project.Server.Library.Security.EffectiveRightMask.Allow, PSResourceManager.PSI.GetString("ADMIN_EFFECTIVE_RIGHTS_RIGHT_MASK_ALLOW_TOOLTIP"));
					val.ImageUrl = pwaImagePath + "cf_53p.png";
					list.Add(val);
					LookupTypeItem val2 = new LookupTypeItem((object)Microsoft.Office.Project.Server.Library.Security.EffectiveRightMask.Deny, PSResourceManager.PSI.GetString("ADMIN_EFFECTIVE_RIGHTS_RIGHT_MASK_DENY_TOOLTIP"));
					val2.ImageUrl = pwaImagePath + "cf_54p.png";
					list.Add(val2);
					LookupTypeItem val3 = new LookupTypeItem((object)Microsoft.Office.Project.Server.Library.Security.EffectiveRightMask.Unknown, PSResourceManager.PSI.GetString("ADMIN_EFFECTIVE_RIGHTS_RIGHT_MASK_UNSPECIFIED_TOOLTIP"));
					val3.ImageUrl = pwaImagePath + "uer_impdeny.png";
					list.Add(val3);
					rightMaskLookup = list;
				}
				return rightMaskLookup;
			}
		}

		public override string Name => "EffectiveRights";

		public override IDictionary<ImportantColumn, string> ImportantColumnNames => importantColumnNames;

		public override bool HierarchyEnabled => false;

		public override bool GanttEnabled => false;

		public override bool LinksEnabled => false;

		public override FieldOrderCollection DefaultSort
		{
			get
			{
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0035: Expected O, but got Unknown
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				//IL_001f: Expected O, but got Unknown
				if (PermissionType != Microsoft.Office.Project.Server.Library.Security.EffectiveRightsPermissionType.View)
				{
					return new FieldOrderCollection((IEnumerable<string>)new string[1] { "WSEC_FEA_ACT_NAME" });
				}
				return new FieldOrderCollection((IEnumerable<string>)new string[1] { "WVIEW_NAME" });
			}
		}

		public override string CustomFieldTableName => string.Empty;

		public override IEnumerable<FieldDataElement> Fields => fields;

		public EffectiveRightsQueryInfo(IPlatformContext platformContext, Security securityBusinessObject, Microsoft.Office.Project.Server.Library.Security.EffectiveRightsPermissionType permissionType, Guid resUid, Guid securityObjectUid, ViewConstants.ViewType viewType)
			: base(platformContext, DataStoreEnum.PublishedStore)
		{
			this.securityBusinessObject = securityBusinessObject;
			this.resUid = resUid;
			this.securityObjectUid = securityObjectUid;
			this.viewType = viewType;
			PermissionType = permissionType;
			InitializeGridColumnInfo();
			InitializeGridColumns();
			InitializeGridFields();
			InitializeImportantColumnNames();
		}

		private void InitializeGridColumnInfo()
		{
			IDictionary<string, EffectiveRightsGridColumnInfo> dictionary = new Dictionary<string, EffectiveRightsGridColumnInfo>();
			dictionary.Add("UID", new EffectiveRightsGridColumnInfo
			{
				Name = "UID",
				ConversionType = ConversionType.Guid,
				Type = typeof(Guid),
				ShouldLocalize = false,
				IsGridFieldOnly = true
			});
			if (PermissionType == Microsoft.Office.Project.Server.Library.Security.EffectiveRightsPermissionType.View)
			{
				dictionary.Add("WVIEW_TYPE", new EffectiveRightsGridColumnInfo
				{
					Name = "WVIEW_TYPE",
					ConversionType = ConversionType.Number,
					Type = typeof(int),
					ShouldLocalize = true,
					IsGridFieldOnly = false,
					IsGroupingRow = true,
					Title = PSResourceManager.PSI.GetString("ADMIN_EFFECTIVE_RIGHTS_VIEW_TYPE_COLUMN_TITLE")
				});
				dictionary.Add("WVIEW_NAME", new EffectiveRightsGridColumnInfo
				{
					Name = "WVIEW_NAME",
					ConversionType = ConversionType.String,
					Type = typeof(string),
					ShouldLocalize = true,
					IsGridFieldOnly = false,
					IsGroupingRow = true,
					Title = PSResourceManager.PSI.GetString("ADMIN_EFFECTIVE_RIGHTS_VIEW_COLUMN_TITLE")
				});
			}
			else
			{
				dictionary.Add("WSEC_FEA_AREA_NAME", new EffectiveRightsGridColumnInfo
				{
					Name = "WSEC_FEA_AREA_NAME",
					ConversionType = ConversionType.String,
					Type = typeof(string),
					ShouldLocalize = true,
					IsGridFieldOnly = false,
					IsGroupingRow = true,
					Title = PSResourceManager.PSI.GetString("ADMIN_EFFECTIVE_RIGHTS_AREA_COLUMN_TITLE")
				});
				dictionary.Add("WSEC_FEA_ACT_NAME", new EffectiveRightsGridColumnInfo
				{
					Name = "WSEC_FEA_ACT_NAME",
					ConversionType = ConversionType.String,
					Type = typeof(string),
					ShouldLocalize = true,
					IsGridFieldOnly = false,
					IsGroupingRow = true,
					Title = PSResourceManager.PSI.GetString("ADMIN_EFFECTIVE_RIGHTS_PERMISSION_COLUMN_TITLE")
				});
				dictionary.Add("PRINCIPAL_UID", new EffectiveRightsGridColumnInfo
				{
					Name = "PRINCIPAL_UID",
					ConversionType = ConversionType.Guid,
					Type = typeof(Guid),
					ShouldLocalize = false,
					IsGridFieldOnly = true
				});
				dictionary.Add("WSEC_PRINCIPAL_NAME", new EffectiveRightsGridColumnInfo
				{
					Name = "WSEC_PRINCIPAL_NAME",
					ConversionType = ConversionType.String,
					Type = typeof(string),
					ShouldLocalize = true,
					IsGridFieldOnly = false,
					Title = PSResourceManager.PSI.GetString("ADMIN_EFFECTIVE_RIGHTS_PRINCIPAL_NAME_COLUMN_TITLE"),
					Width = 200
				});
			}
			if (PermissionType != Microsoft.Office.Project.Server.Library.Security.EffectiveRightsPermissionType.Global)
			{
				dictionary.Add("WSEC_CAT_UID", new EffectiveRightsGridColumnInfo
				{
					Name = "WSEC_CAT_UID",
					ConversionType = ConversionType.Guid,
					Type = typeof(Guid),
					ShouldLocalize = false,
					IsGridFieldOnly = true
				});
				dictionary.Add("WSEC_CAT_NAME", new EffectiveRightsGridColumnInfo
				{
					Name = "WSEC_CAT_NAME",
					ConversionType = ConversionType.String,
					Type = typeof(string),
					ShouldLocalize = true,
					IsGridFieldOnly = false,
					Title = PSResourceManager.PSI.GetString("ADMIN_EFFECTIVE_RIGHTS_CATEGORY_NAME_COLUMN_TITLE"),
					Width = 200
				});
			}
			dictionary.Add("WSEC_RIGHT_MASK", new EffectiveRightsGridColumnInfo
			{
				Name = "WSEC_RIGHT_MASK",
				ConversionType = ConversionType.Number,
				Type = typeof(int),
				ShouldLocalize = true,
				IsGridFieldOnly = false,
				Title = PSResourceManager.PSI.GetString("ADMIN_EFFECTIVE_RIGHTS_RIGHT_COLUMN_TITLE"),
				Width = 50
			});
			effectiveRightsGridColumnInfoMap = dictionary;
		}

		private void InitializeGridColumns()
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			List<GridColumn> list = new List<GridColumn>();
			foreach (EffectiveRightsGridColumnInfo value in effectiveRightsGridColumnInfoMap.Values)
			{
				if (!value.IsGridFieldOnly)
				{
					GridColumn val = new GridColumn();
					val.FieldKey = value.Name;
					((BaseGridColumn)val).Name = value.Title;
					((BaseGridColumn)val).Width = value.Width;
					val.IsVisible = !value.IsGroupingRow;
					list.Add(val);
				}
			}
			gridColumns = list;
		}

		private void InitializeGridFields()
		{
			List<FieldDataElement> list = new List<FieldDataElement>();
			foreach (EffectiveRightsGridColumnInfo value in effectiveRightsGridColumnInfoMap.Values)
			{
				if (value.Name == "WSEC_RIGHT_MASK")
				{
					list.Add(new FieldDataElement("EffectiveRights", value.Name, value.ShouldLocalize, value.ConversionType));
				}
				else
				{
					list.Add(new FieldDataElement("EffectiveRights", value.Name, value.ShouldLocalize, value.ConversionType));
				}
			}
			fields = list;
		}

		private void InitializeImportantColumnNames()
		{
			importantColumnNames = new Dictionary<ImportantColumn, string>
			{
				{
					ImportantColumn.Key,
					"UID"
				},
				{
					ImportantColumn.OutlineText,
					(PermissionType == Microsoft.Office.Project.Server.Library.Security.EffectiveRightsPermissionType.View) ? "WSEC_CAT_NAME" : "WSEC_PRINCIPAL_NAME"
				}
			};
		}

		private void FillDataSetForGlobalPermissions(DataSet businessObjectDS, DataSet queryInfoDS)
		{
			PermissionDataSet permissionDataSet = new Security(base.Context).ReadGlobalPermissions();
			DataTable dataTable = businessObjectDS.Tables[0];
			DataTable features = permissionDataSet.Features;
			DataTable actions = permissionDataSet.Actions;
			DataTable dataTable2 = businessObjectDS.Tables[1];
			DataTable dataTable3 = queryInfoDS.Tables[0];
			DataRow defaultDetailRow = dataTable.NewRow();
			DataRow defaultPrincipalRow = dataTable2.NewRow();
			defaultDetailRow.ItemArray = new object[3]
			{
				Guid.Empty,
				Guid.Empty,
				0
			};
			defaultPrincipalRow.ItemArray = new object[3]
			{
				Guid.Empty,
				Guid.Empty,
				PSResourceManager.PSI.GetString("ADMIN_EFFECTIVE_RIGHTS_RIGHT_MASK_UNSPECIFIED_TOOLTIP")
			};
			var enumerable = from a in features.AsEnumerable()
				join n in actions.AsEnumerable() on a["WSEC_FEA_ACT_UID"] equals n["WSEC_FEA_ACT_PARENT"]
				join d in dataTable.AsEnumerable() on n["WSEC_FEA_ACT_UID"] equals d["WSEC_FEA_ACT_UID"] into d_join
				from d1 in d_join.DefaultIfEmpty(defaultDetailRow)
				join q in dataTable2.AsEnumerable() on d1["WSEC_PRINCIPAL_UID"] equals q["WSEC_PRINCIPAL_UID"] into q_join
				from q1 in q_join.DefaultIfEmpty(defaultPrincipalRow)
				orderby q1["WSEC_PRINCIPAL_NAME"]
				select new
				{
					WSEC_FEA_AREA_NAME = a["WSEC_FEA_ACT_NAME"],
					WSEC_FEA_ACT_UID = n["WSEC_FEA_ACT_UID"],
					WSEC_FEA_ACT_NAME = n["WSEC_FEA_ACT_NAME"],
					PRINCIPAL_UID = q1["PRINCIPAL_UID"],
					WSEC_PRINCIPAL_NAME = q1["WSEC_PRINCIPAL_NAME"],
					WSEC_RIGHT_MASK = d1["WSEC_RIGHT_MASK"]
				};
			foreach (var item in enumerable)
			{
				dataTable3.Rows.Add(PSUtility.NewSequentialUid(), item.WSEC_FEA_AREA_NAME, item.WSEC_FEA_ACT_NAME, item.PRINCIPAL_UID, item.WSEC_PRINCIPAL_NAME, item.WSEC_RIGHT_MASK);
			}
		}

		private void FillDataSetForCategoryPermissions(DataSet businessObjectDS, DataSet queryInfoDS)
		{
			DataTable dataTable = businessObjectDS.Tables[0];
			DataTable dataTable2 = businessObjectDS.Tables[1];
			DataTable source = businessObjectDS.Tables[2];
			DataTable dataTable3 = businessObjectDS.Tables[3];
			DataTable dataTable4 = queryInfoDS.Tables[0];
			string text = (from r in source.AsEnumerable()
				where ((Guid)r["WSEC_FEA_ACT_UID"] == PSSecurityCategoryPermission.FeatureProject && PermissionType == Microsoft.Office.Project.Server.Library.Security.EffectiveRightsPermissionType.Project) || ((Guid)r["WSEC_FEA_ACT_UID"] == PSSecurityCategoryPermission.FeatureResource && PermissionType == Microsoft.Office.Project.Server.Library.Security.EffectiveRightsPermissionType.Resource)
				select (string)r["WSEC_FEA_ACT_NAME"]).First();
			DataRow defaultDetailRow = dataTable.NewRow();
			DataRow defaultCatRow = dataTable2.NewRow();
			DataRow defaultPrincipalRow = dataTable3.NewRow();
			defaultDetailRow.ItemArray = new object[4]
			{
				Guid.Empty,
				Guid.Empty,
				Guid.Empty,
				0
			};
			defaultCatRow.ItemArray = new object[2]
			{
				Guid.Empty,
				PSResourceManager.PSI.GetString("ADMIN_EFFECTIVE_RIGHTS_RIGHT_MASK_UNSPECIFIED_TOOLTIP")
			};
			defaultPrincipalRow.ItemArray = new object[3]
			{
				Guid.Empty,
				Guid.Empty,
				PSResourceManager.PSI.GetString("ADMIN_EFFECTIVE_RIGHTS_RIGHT_MASK_UNSPECIFIED_TOOLTIP")
			};
			var enumerable = from n in source.AsEnumerable()
				join d in dataTable.AsEnumerable() on n["WSEC_FEA_ACT_UID"] equals d["WSEC_FEA_ACT_UID"] into d_join
				from d1 in d_join.DefaultIfEmpty(defaultDetailRow)
				join c in dataTable2.AsEnumerable() on d1["WSEC_CAT_UID"] equals c["WSEC_CAT_UID"] into c_join
				from c1 in c_join.DefaultIfEmpty(defaultCatRow)
				join q in dataTable3.AsEnumerable() on d1["WSEC_PRINCIPAL_UID"] equals q["WSEC_PRINCIPAL_UID"] into q_join
				from q1 in q_join.DefaultIfEmpty(defaultPrincipalRow)
				where (Guid)n["WSEC_FEA_ACT_UID"] != PSSecurityCategoryPermission.FeatureProject && (Guid)n["WSEC_FEA_ACT_UID"] != PSSecurityCategoryPermission.FeatureResource
				orderby q1["WSEC_PRINCIPAL_NAME"], c1["WSEC_CAT_NAME"]
				select new
				{
					WSEC_FEA_ACT_UID = n["WSEC_FEA_ACT_UID"],
					WSEC_FEA_ACT_NAME = n["WSEC_FEA_ACT_NAME"],
					PRINCIPAL_UID = q1["PRINCIPAL_UID"],
					WSEC_PRINCIPAL_NAME = q1["WSEC_PRINCIPAL_NAME"],
					WSEC_CAT_UID = c1["WSEC_CAT_UID"],
					WSEC_CAT_NAME = c1["WSEC_CAT_NAME"],
					WSEC_RIGHT_MASK = d1["WSEC_RIGHT_MASK"]
				};
			foreach (var item in enumerable)
			{
				Guid guid = (Guid)item.WSEC_CAT_UID;
				string text2 = (string)item.WSEC_CAT_NAME;
				if (PermissionType == Microsoft.Office.Project.Server.Library.Security.EffectiveRightsPermissionType.Project)
				{
					KeyValuePair<Guid, string>? keyValuePair2;
					KeyValuePair<Guid, string>? keyValuePair = (keyValuePair2 = StripProjectCategoryColumn(text2));
					if (keyValuePair.HasValue)
					{
						guid = keyValuePair2.Value.Key;
						text2 = PSResourceManager.PSI.GetString("ADMIN_EFFECTIVE_RIGHTS_PROJECT_CATEGORY_COLUMN_DATA_PREFIX") + keyValuePair2.Value.Value;
					}
				}
				dataTable4.Rows.Add(PSUtility.NewSequentialUid(), text, item.WSEC_FEA_ACT_NAME, item.PRINCIPAL_UID, item.WSEC_PRINCIPAL_NAME, guid, text2, item.WSEC_RIGHT_MASK);
			}
		}

		private void FillDataSetForViews(DataSet businessObjectDS, DataSet queryInfoDS)
		{
			DataTable dataTable = businessObjectDS.Tables[0];
			DataTable dataTable2 = businessObjectDS.Tables[1];
			DataTable source = businessObjectDS.Tables[2];
			DataTable dataTable3 = queryInfoDS.Tables[0];
			DataRow defaultDetailRow = dataTable.NewRow();
			DataRow defaultCatRow = dataTable2.NewRow();
			defaultDetailRow.ItemArray = new object[2]
			{
				Guid.Empty,
				Guid.Empty
			};
			defaultCatRow.ItemArray = new object[2]
			{
				Guid.Empty,
				PSResourceManager.PSI.GetString("ADMIN_EFFECTIVE_RIGHTS_RIGHT_MASK_UNSPECIFIED_TOOLTIP")
			};
			var enumerable = from v in source.AsEnumerable()
				join d in dataTable.AsEnumerable() on v["WVIEW_UID"] equals d["WVIEW_UID"] into d_join
				from d1 in d_join.DefaultIfEmpty(defaultDetailRow)
				join c in dataTable2.AsEnumerable() on d1["WSEC_CAT_UID"] equals c["WSEC_CAT_UID"] into c_join
				from c1 in c_join.DefaultIfEmpty(defaultCatRow)
				orderby c1["WSEC_CAT_NAME"]
				select new
				{
					WVIEW_NAME = v["WVIEW_NAME"],
					WSEC_CAT_UID = c1["WSEC_CAT_UID"],
					WSEC_CAT_NAME = c1["WSEC_CAT_NAME"]
				};
			foreach (var item in enumerable)
			{
				Microsoft.Office.Project.Server.Library.Security.EffectiveRightMask effectiveRightMask = ((!((Guid)item.WSEC_CAT_UID == Guid.Empty)) ? Microsoft.Office.Project.Server.Library.Security.EffectiveRightMask.Allow : Microsoft.Office.Project.Server.Library.Security.EffectiveRightMask.Unknown);
				dataTable3.Rows.Add(PSUtility.NewSequentialUid(), (int)viewType, item.WVIEW_NAME, item.WSEC_CAT_UID, item.WSEC_CAT_NAME, effectiveRightMask);
			}
		}

		private static KeyValuePair<Guid, string>? StripProjectCategoryColumn(string colData)
		{
			KeyValuePair<Guid, string>? result = null;
			int length = Guid.Empty.ToString(null, CultureInfo.InvariantCulture).Length;
			int length2 = "PROJ_".Length;
			if (colData.StartsWith("PROJ_") && colData.Length > length + length2)
			{
				string input = colData.Substring(length2, length);
				if (Guid.TryParse(input, out var result2))
				{
					result = new KeyValuePair<Guid, string>(result2, colData.Substring(length + length2 + 1));
				}
			}
			return result;
		}

		public override TextConverter GetTextConvForRecord(DataRow row)
		{
			return new TextConverter(base.Context);
		}

		public override ConversionType GetConversionType(string fieldName)
		{
			return effectiveRightsGridColumnInfoMap[fieldName].ConversionType;
		}

		public override DataSet Query()
		{
			Guid securityObjectTypeUid = Guid.Empty;
			if (PermissionType == Microsoft.Office.Project.Server.Library.Security.EffectiveRightsPermissionType.Project)
			{
				securityObjectTypeUid = PSSecurityObjectType.Project;
			}
			else if (PermissionType == Microsoft.Office.Project.Server.Library.Security.EffectiveRightsPermissionType.Resource)
			{
				securityObjectTypeUid = PSSecurityObjectType.Resource;
			}
			DataSet businessObjectDS = securityBusinessObject.ReadUserEffectiveRights(PermissionType, resUid, securityObjectTypeUid, securityObjectUid, (int)viewType, base.Context.LCID);
			DataSet dataSet = new DataSet();
			DataTable dataTable = new DataTable(Name);
			foreach (EffectiveRightsGridColumnInfo value in effectiveRightsGridColumnInfoMap.Values)
			{
				dataTable.Columns.Add(new DataColumn(value.Name, value.Type));
			}
			dataSet.Tables.Add(dataTable);
			switch (PermissionType)
			{
			case Microsoft.Office.Project.Server.Library.Security.EffectiveRightsPermissionType.Global:
				FillDataSetForGlobalPermissions(businessObjectDS, dataSet);
				break;
			case Microsoft.Office.Project.Server.Library.Security.EffectiveRightsPermissionType.Project:
			case Microsoft.Office.Project.Server.Library.Security.EffectiveRightsPermissionType.Resource:
				FillDataSetForCategoryPermissions(businessObjectDS, dataSet);
				break;
			case Microsoft.Office.Project.Server.Library.Security.EffectiveRightsPermissionType.View:
				FillDataSetForViews(businessObjectDS, dataSet);
				break;
			}
			return dataSet;
		}

		public override void PopulateGroupingRows(GridSerializer gs, IEnumerable<GroupingNode> nodes)
		{
			foreach (GroupingNode node in nodes)
			{
				Microsoft.Office.Project.Server.Library.Security.EffectiveRightMask effectiveRightMask = Microsoft.Office.Project.Server.Library.Security.EffectiveRightMask.Unknown;
				if (((HierarchyNode)node).Children.Any((HierarchyNode n) => (int)(double)n.Row["WSEC_RIGHT_MASK"] == 1))
				{
					effectiveRightMask = Microsoft.Office.Project.Server.Library.Security.EffectiveRightMask.Deny;
				}
				else if (((HierarchyNode)node).Children.Count > 0)
				{
					effectiveRightMask = (Microsoft.Office.Project.Server.Library.Security.EffectiveRightMask)(double)((HierarchyNode)node).Children[0].Row["WSEC_RIGHT_MASK"];
				}
				((HierarchyNode)node).Row["WSEC_RIGHT_MASK"] = effectiveRightMask;
			}
		}
	}

	private class PermissionInfo
	{
		private Guid _permUid;

		private bool _allow;

		private bool _deny;

		private int _objType;

		public Guid PermUid => _permUid;

		public bool Allow => _allow;

		public bool Deny => _deny;

		public int ObjType
		{
			get
			{
				return _objType;
			}
			set
			{
				_objType = value;
			}
		}

		public PermissionInfo(Guid permUid, bool allow, bool deny)
			: this(permUid)
		{
			_allow = allow;
			_deny = deny;
		}

		public PermissionInfo(Guid permUid)
		{
			_permUid = permUid;
		}

		public override bool Equals(object obj)
		{
			PermissionInfo permissionInfo = (PermissionInfo)obj;
			if (PermUid == permissionInfo.PermUid && Allow == permissionInfo.Allow)
			{
				return Deny == permissionInfo.Deny;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return PermUid.GetHashCode();
		}
	}

	public class SecurityCategoryChanges
	{
		private DataRowState _state;

		private Dictionary<Guid, SecurityCategoryRelationChange> _relationChanges;

		public DataRowState State => _state;

		public Dictionary<Guid, SecurityCategoryRelationChange> RelationChanges => _relationChanges;

		public SecurityCategoryChanges(DataRowState state)
		{
			_state = state;
			_relationChanges = new Dictionary<Guid, SecurityCategoryRelationChange>();
		}
	}

	public class SecurityCategoryRelationChange
	{
		private Guid _relationUid;

		private Microsoft.Office.Project.Server.Library.Security.SecurityPrincipalType _principalType;

		private Guid _principalUid;

		private DataRowState _rowState;

		private List<Guid> _changedPermissions;

		private List<Guid> _deletedPermissions;

		public Guid RelationUid
		{
			get
			{
				return _relationUid;
			}
			set
			{
				_relationUid = value;
			}
		}

		public Microsoft.Office.Project.Server.Library.Security.SecurityPrincipalType PrincipalType
		{
			get
			{
				return _principalType;
			}
			set
			{
				_principalType = value;
			}
		}

		public Guid PrincipalUid
		{
			get
			{
				return _principalUid;
			}
			set
			{
				_principalUid = value;
			}
		}

		public DataRowState RowState
		{
			get
			{
				return _rowState;
			}
			set
			{
				_rowState = value;
			}
		}

		public List<Guid> ChangedPermissions => _changedPermissions;

		public List<Guid> DeletedPermissions => _deletedPermissions;

		public SecurityCategoryRelationChange(Microsoft.Office.Project.Server.Library.Security.SecurityPrincipalType principalType, Guid principalUid, DataRowState rowState)
		{
			_relationUid = Guid.Empty;
			_principalType = principalType;
			_principalUid = principalUid;
			_rowState = rowState;
			_changedPermissions = new List<Guid>();
			_deletedPermissions = new List<Guid>();
		}
	}

	public const int ViewTypePortfolio = 0;

	private Lazy<SPSecurityModeLogic> _spSecurityModeLogic;

	private Dictionary<Guid, object> AllCategoryPermGuids => AppendGuidArrayToDictionary(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(ReadCategoryPermissionsInternal().Actions, "WSEC_FEA_ACT_UID"), new Dictionary<Guid, object>());

	private Dictionary<Guid, object> AllProjectCategoryPermGuids => AppendGuidArrayToDictionary(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(ReadProjectCategoryPermissionsAll().Actions, "WSEC_FEA_ACT_UID"), new Dictionary<Guid, object>());

	private Dictionary<Guid, object> AllGlobalPermGuids => AppendGuidArrayToDictionary(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(ReadGlobalPermissions().Actions, "WSEC_FEA_ACT_UID"), new Dictionary<Guid, object>());

	private Dictionary<Guid, object> AllCategoryGuids => AppendGuidArrayToDictionary(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(_context.Dal.Operational.Admin.ReadCategoryList().SecurityCategories, "WSEC_CAT_UID"), AllProjectCategoryGuids);

	private Dictionary<Guid, object> AllProjectCategoryGuids => AppendGuidArrayToDictionary(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(_context.Dal.Operational.Admin.ReadProjectCategoryList().ProjectCategories, "WSEC_CAT_UID"), new Dictionary<Guid, object>());

	private Dictionary<Guid, object> AllGroupGuids => AppendGuidArrayToDictionary(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(_context.Dal.Operational.Admin.ReadGroupList().SecurityGroups, "WSEC_GRP_UID"), new Dictionary<Guid, object>());

	private Dictionary<Guid, object> AllUserGuids => AppendGuidArrayToDictionary(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(new Resource(_context).ReadUserListAll().Resources, "RES_UID"), new Dictionary<Guid, object>());

	private Dictionary<Guid, object> AllProjectGuids => AppendGuidArrayToDictionary(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(new Project(_context).ReadProjectList().Project, "PROJ_UID"), new Dictionary<Guid, object>());

	private Dictionary<Guid, object> AllResourceGuids => AppendGuidArrayToDictionary(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(new Resource(_context).ReadResourceListAll().Resources, "RES_UID"), new Dictionary<Guid, object>());

	private static Dictionary<Guid, object> AllObjectTypeGuids
	{
		get
		{
			Dictionary<Guid, object> dictionary = new Dictionary<Guid, object>();
			dictionary[PSSecurityObjectType.Project] = null;
			dictionary[PSSecurityObjectType.Resource] = null;
			dictionary[PSSecurityObjectType.View] = null;
			return dictionary;
		}
	}

	internal Microsoft.Office.Project.Server.Library.Security.PermissionMode SecurityMode
	{
		get
		{
			return _spSecurityModeLogic.Value.SecurityMode;
		}
		set
		{
			_spSecurityModeLogic.Value.SecurityMode = value;
		}
	}

	public Security(IPlatformContext context)
		: base(context)
	{
		Func<SPSecurityModeLogic> valueFactory = () => new SPSecurityModeLogic(_context, this);
		_spSecurityModeLogic = new Lazy<SPSecurityModeLogic>(valueFactory);
	}

	public static bool CheckSecurableObjectsAccess(Guid[] requestedUids, Guid[] allowedUids, IPSError error)
	{
		if (allowedUids == null || allowedUids.Length < 1)
		{
			return false;
		}
		if (requestedUids == null || requestedUids.Length < 1)
		{
			return true;
		}
		Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
		foreach (Guid key in allowedUids)
		{
			dictionary[key] = true;
		}
		bool result = true;
		foreach (Guid guid in requestedUids)
		{
			if (!dictionary.ContainsKey(guid))
			{
				result = false;
				error.AddArrayItemErrorTag(1920493678u, ULSCat.msoulscat_PS_ProjectSecurity, guid, string.Empty, PSErrorID.GeneralSecurityAccessDenied);
			}
		}
		return result;
	}

	public bool CheckUserGlobalPermission(Guid globalPermissionUid)
	{
		return _context.Security.AccessCheckGlobal(globalPermissionUid);
	}

	public bool[] CheckUserGlobalPermissions(Guid[] globalPermissionUids)
	{
		return globalPermissionUids.Select((Guid perm) => _context.Security.AccessCheckGlobal(perm)).ToArray();
	}

	public bool CheckUserObjectPermission(Guid objectUid, Guid objectTypeUid, Guid categoryPermissionUid)
	{
		if (objectTypeUid == PSSecurityObjectType.Project)
		{
			return CheckUserProjectPermission(objectUid, categoryPermissionUid);
		}
		if (objectTypeUid == PSSecurityObjectType.Resource)
		{
			return CheckUserResourcePermission(objectUid, categoryPermissionUid);
		}
		_context.Error.AddGeneralErrorTag(896872805u, ULSCat.msoulscat_PS_ProjectSecurity, "", PSErrorID.SecurityInvalidObjectType);
		return false;
	}

	public bool[] CheckUserObjectPermissions(Guid objectUid, Guid objectTypeUid, Guid[] categoryPermissionUids)
	{
		if (objectTypeUid == PSSecurityObjectType.Project)
		{
			return CheckUserProjectPermissions(objectUid, categoryPermissionUids);
		}
		if (objectTypeUid == PSSecurityObjectType.Resource)
		{
			return CheckUserResourcePermissions(objectUid, categoryPermissionUids);
		}
		_context.Error.AddGeneralErrorTag(655507u, ULSCat.msoulscat_PS_ProjectSecurity, "", PSErrorID.SecurityInvalidObjectType);
		return new bool[categoryPermissionUids.Length];
	}

	public bool CheckUserProjectPermission(Guid projectUid, Guid categoryPermissionUid)
	{
		return _context.Security.AccessCheckProject(categoryPermissionUid, projectUid);
	}

	public bool[] CheckUserProjectPermissions(Guid projectUid, Guid[] categoryPermissionUids)
	{
		return categoryPermissionUids.Select((Guid perm) => _context.Security.AccessCheckProject(perm, projectUid)).ToArray();
	}

	public bool CheckUserResourcePermission(Guid resourceUid, Guid categoryPermissionUid)
	{
		return _context.Security.AccessCheckResource(categoryPermissionUid, resourceUid);
	}

	public bool[] CheckUserResourcePermissions(Guid resourceUid, Guid[] categoryPermissionUids)
	{
		return categoryPermissionUids.Select((Guid perm) => _context.Security.AccessCheckResource(perm, resourceUid)).ToArray();
	}

	[Obsolete("The IsGlobalPermissionDeniedOnUser method has been deprecated.  It cannot work in security modes that do not support explicit deny.")]
	public bool IsGlobalPermissionDeniedOnUser(Guid globalPermissionUid)
	{
		return true;
	}

	public Guid[] FilterUserObjectListPermission(Guid permissionUid, Guid objectType, Guid[] objectUids)
	{
		DataSet dataSet = _context.Dal.Security.ReadGrantedCategoryPermissionsForUserOnObjects(_context.EncodedClaims, _context.ResId, objectType, objectUids.ToSet());
		return (from dr in dataSet.Tables[0].Rows.OfType<DataRow>()
			where dr.Field<Guid>("WSEC_FEA_ACT_UID") == permissionUid
			select dr.Field<Guid>("OBJ_UID")).ToArray();
	}

	public bool CheckUserObjectListPermission(Guid permissionUid, Guid objectType, Guid[] objectUids)
	{
		if (objectUids == null || objectUids.Length == 0)
		{
			return true;
		}
		Guid[] array = FilterUserObjectListPermission(permissionUid, objectType, objectUids);
		if (array.Length != objectUids.Length)
		{
			foreach (Guid item in objectUids.Except(array))
			{
				_context.Error.AddArrayItemErrorTag(880424760u, ULSCat.msoulscat_PS_ProjectSecurity, item, "", PSErrorID.GeneralSecurityAccessDenied);
			}
			return false;
		}
		return true;
	}

	internal HashSet<Guid> GetSecurityTrimmedProjectUIDs(IEnumerable<Guid> projectUids, Guid permission)
	{
		Guid[] allProjectsResCanAccess = GetAllProjectsResCanAccess(permission, null);
		HashSet<Guid> hashSet = null;
		if (projectUids != null && projectUids.Count() > 0)
		{
			return FilterUserObjectListPermission(permission, PSSecurityObjectType.Project, projectUids.ToArray()).ToSet();
		}
		return allProjectsResCanAccess.ToSet();
	}

	public Guid[] GetAllProjectsResCanAccess(Guid actionGuid, Guid? viewUid)
	{
		DataSet allProjectsResCanViewByViewID = _context.Dal.Operational.Security.GetAllProjectsResCanViewByViewID(_context.EncodedClaims, _context.ResId, actionGuid, viewUid);
		return (from dr in allProjectsResCanViewByViewID.Tables[0].Rows.OfType<DataRow>()
			select dr.Field<Guid>(0)).ToArray();
	}

	public Guid[] GetResourcesResCanViewByViewID(Guid actionGuid, Guid viewUid, bool getEntOnly)
	{
		DataSet allResourcesResCanViewByViewID = _context.Dal.Operational.Security.GetAllResourcesResCanViewByViewID(_context.EncodedClaims, _context.ResId, actionGuid, viewUid, getEntOnly ? 1 : 0);
		return (from dr in allResourcesResCanViewByViewID.Tables[0].Rows.OfType<DataRow>()
			select dr.Field<Guid>(0)).ToArray();
	}

	public ResourceDataSet GetAllResourcesResCanView(Guid fea_act_uid)
	{
		return _context.Dal.Operational.Security.GetAllResourcesResCanView(_context.EncodedClaims, _context.ResId, fea_act_uid);
	}

	public HashSet<Guid> GetResourceResCanViewWithAllResourceCategoryPermission()
	{
		ResourceDataSet allResourcesResCanView = _context.Dal.Operational.Security.GetAllResourcesResCanView(_context.EncodedClaims, _context.ResId, PSSecurityCategoryPermission.EditEnterpriseResourceData);
		allResourcesResCanView.Merge(_context.Dal.Operational.Security.GetAllResourcesResCanView(_context.EncodedClaims, _context.ResId, PSSecurityCategoryPermission.ViewEnterpriseResourceData));
		return (from dr in allResourcesResCanView.Tables[0].Rows.OfType<DataRow>()
			select dr.Field<Guid>(0)).ToSet();
	}

	[Obsolete]
	internal PermissionBitmask ReadGrantedGlobalPermissionsForOtherUser_NONCLAIMSCOMPLIANT(Guid userUid)
	{
		if (SecurityMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint)
		{
			throw new InvalidOperationException("ReadGrantedGlobalPermissionsForOtherUser is not supported in SharePoint permission mode");
		}
		DataSet userAccountsByResUid = _context.Dal.Operational.Security.GetUserAccountsByResUid(new HashSet<Guid> { userUid });
		string account = userAccountsByResUid.Tables[0].Rows[0].Field<string>("WRES_CLAIMS_ACCOUNT");
		string item = ClaimsHelper.ConvertAccountFormat(account);
		DataSet dataSet = ((!AuthUserByAccountStatsDatabaseUpgrade.IsInstalled(_context.Dal) || KillSwitch.AuthUserByAccountStatsKillSwitch_IsActivated) ? _context.Dal.Operational.Security.ReadGrantedGlobalPermissionsForUser_Obsolete(new HashSet<string> { item }, userUid) : _context.Dal.Operational.Security.ReadGrantedGlobalPermissionsForUser2(new HashSet<string> { item }, userUid));
		IEnumerable<Guid> permissionUids = from dr in dataSet.Tables["Permissions"].Rows.OfType<DataRow>()
			select dr.Field<Guid>("GRANTED_PERMISSIONS");
		return new PermissionBitmask(PermissionMetadata.PermissionType.Global, permissionUids);
	}

	[Obsolete]
	internal PermissionBitmask ReadGrantedCategoryPermissionsForOtherUserOnObject_NONCLAIMSCOMPLIANT(Guid userUid, Guid objTypeUid, Guid obj)
	{
		if (SecurityMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint)
		{
			throw new InvalidOperationException("ReadGrantedCategoryPermissionsForOtherUserOnObjects is not supported in SharePoint permission mode");
		}
		DataSet userAccountsByResUid = _context.Dal.Operational.Security.GetUserAccountsByResUid(new HashSet<Guid> { userUid });
		string account = userAccountsByResUid.Tables[0].Rows[0].Field<string>("WRES_CLAIMS_ACCOUNT");
		string item = ClaimsHelper.ConvertAccountFormat(account);
		DataSet dataSet = _context.Dal.Operational.Security.ReadGrantedCategoryPermissionsForUserOnObjects(new HashSet<string> { item }, userUid, objTypeUid, new HashSet<Guid> { obj });
		IEnumerable<Guid> permissionUids = from dr in dataSet.Tables[0].Rows.OfType<DataRow>()
			select dr.Field<Guid>("WSEC_FEA_ACT_UID");
		PermissionMetadata.PermissionType permissionType = ((objTypeUid == PSSecurityObjectType.Project) ? PermissionMetadata.PermissionType.ProjectCategory : PermissionMetadata.PermissionType.ResourceCategory);
		return new PermissionBitmask(permissionType, permissionUids);
	}

	public bool CheckTaskAccess(Guid taskGuid)
	{
		DataSet dataSet = _context.Dal.Operational.Security.CheckTaskAccess(_context.ResId, taskGuid);
		return (int)dataSet.Tables[0].Rows[0][0] > 0;
	}

	public bool CheckOnProjectTeam(Guid projGuid)
	{
		return CheckOnProjectTeam(_context.ResId, projGuid);
	}

	public bool CheckOnProjectTeam(Guid resGuid, Guid projGuid)
	{
		DataSet dataSet = _context.Dal.Operational.Security.CheckOnProjectTeam(resGuid, projGuid);
		return (int)dataSet.Tables[0].Rows[0][0] > 0;
	}

	public bool CheckAssignmentAccess(Guid assnGuid)
	{
		return CheckAssignmentAccess(assnGuid, forReading: true);
	}

	public bool CheckAssignmentAccess(Guid assnGuid, bool forReading)
	{
		DataSet dataSet = _context.Dal.Operational.Security.CheckAssignmentAccess(_context.ResId, assnGuid, forReading ? 1 : 0);
		return (int)dataSet.Tables[0].Rows[0][0] > 0;
	}

	public bool CheckTransactionAccess(Guid transGuid)
	{
		DataSet dataSet = _context.Dal.Operational.Security.CheckTransactionAccess(_context.ResId, transGuid);
		return (int)dataSet.Tables[0].Rows[0][0] > 0;
	}

	public DataSet ReadUserGrantedGlobalPermissions()
	{
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		DataSet dataSet2 = dataSet;
		DataTable dataTable = dataSet2.Tables.Add("Permissions");
		dataTable.Columns.Add("GRANTED_PERMISSIONS", typeof(Guid));
		foreach (Guid globalPermission in _context.Security.GetGlobalPermissions())
		{
			dataTable.Rows.Add(globalPermission);
		}
		return dataSet2;
	}

	public DataSet ReadEffectiveCategoryPermissionsOnObjects(Guid objTypeUid, Guid[] objUids)
	{
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		DataSet dataSet2 = dataSet;
		DataTable dataTable = dataSet2.Tables.Add();
		dataTable.Columns.Add("OBJ_UID", typeof(Guid));
		dataTable.Columns.Add("WSEC_FEA_ACT_UID", typeof(Guid));
		IDictionary<Guid, PermissionBitmask> dictionary = null;
		if (objTypeUid == PSSecurityObjectType.Project)
		{
			dictionary = _context.Security.GetProjectPermissions(objUids.ToSet());
		}
		else if (objTypeUid == PSSecurityObjectType.Resource)
		{
			dictionary = _context.Security.GetResourcePermissions(objUids.ToSet());
		}
		if (dictionary != null)
		{
			foreach (KeyValuePair<Guid, PermissionBitmask> item in dictionary)
			{
				foreach (Guid item2 in item.Value)
				{
					dataTable.Rows.Add(item.Key, item2);
				}
			}
		}
		return dataSet2;
	}

	private static void TrimCategoryNames(SecurityCategoriesDataSet categories)
	{
		foreach (SecurityCategoriesDataSet.SecurityCategoriesRow row in categories.SecurityCategories.Rows)
		{
			row.WSEC_CAT_NAME = row.WSEC_CAT_NAME.Trim();
		}
	}

	private static void TrimGroupNames(SecurityGroupsDataSet groups)
	{
		foreach (SecurityGroupsDataSet.SecurityGroupsRow row in groups.SecurityGroups.Rows)
		{
			row.WSEC_GRP_NAME = row.WSEC_GRP_NAME.Trim();
		}
	}

	public void SetGroups(SecurityGroupsDataSet group)
	{
		_context.Error.SendTraceTag(947153256u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, $"Calling SetGroups method. User ID = {_context.ResId}");
		if (PerformPsiSecurityModeCheck())
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)238, (ProjectEntity)20);
			SetGroupsInternal(group, validate: true);
		}
	}

	private bool ValidateAndNormalizeSecurityGroupUpdate(SecurityGroupsDataSet group, bool isCreation)
	{
		if (_context.Error.HasErrors)
		{
			ULS.SendTraceTag(1443846u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "ValidateSecurityGroupUpdate: There are errors before validating SecurityGroupDataSet, validation interrupted");
		}
		else
		{
			Validation validation = new Validation(_context, AdminDal._SecurityGroupsTableInfo, group.SecurityGroups);
			Guid[] array = new Guid[2]
			{
				PSSecurityGlobalPermission.ManageUsersAndGroups,
				PSSecurityGlobalPermission.ManageActiveDirectorySettings
			};
			validation.ValidateChanges(array, array, array);
			if (isCreation)
			{
				Validation.CheckDataRowStatesForCreate(group, _context);
				ValidateNewGroupUidsUnique(group);
			}
			ValidateGroupDataSet(group);
			ValidateADGroupsAndSetADGroupNames(group);
		}
		return !_context.Error.HasErrors;
	}

	internal void SetGroupsInternal(SecurityGroupsDataSet group, bool validate)
	{
		if (group == null)
		{
			_context.Error.AddGeneralErrorTag(909339186u, ULSCat.msoulscat_PS_Administration, "groups", PSErrorID.GeneralParameterCannotBeNull);
		}
		else
		{
			if (AnyRowsCreatedOrDeleted(group.SecurityGroups))
			{
				return;
			}
			TrimGroupNames(group);
			if (validate && !ValidateAndNormalizeSecurityGroupUpdate(group, isCreation: false))
			{
				return;
			}
			SecurityGroupsDataSet securityGroupsDataSet = _context.Dal.Operational.Admin.ReadGroupSummariesAll();
			PrjAdminResourceManager.TrimChanges(group.SecurityGroups, securityGroupsDataSet.SecurityGroups, _context, "WSEC_GRP_NAME", "WSEC_GRP_DESC");
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
			SecurityEventManager.StorePostMethodsToFire storePostMethodsToFire = new SecurityEventManager.StorePostMethodsToFire(_context, serverEventManager.Security);
			foreach (SecurityGroupsDataSet.SecurityGroupsRow row in group.SecurityGroups.Rows)
			{
				if (((group.SecurityGroups.Columns["WSEC_GRP_AD_GROUP"] != null && row.IsWSEC_GRP_AD_GUIDNull()) || row.WSEC_GRP_AD_GUID == Guid.Empty) && group.SecurityGroups.Columns["WSEC_GRP_AD_LASTSYNC"] != null)
				{
					row.SetWSEC_GRP_AD_LASTSYNCNull();
				}
				_context.Error.SendTraceTag(947153257u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, $"SetGroups method. Group ID = {row.WSEC_GRP_UID}. Group Name = {PIIUtility.FormatForPIIScrub(row.WSEC_GRP_NAME)}");
				group.AcceptChanges();
				row.SetModified();
			}
			serverEventManager.Security.FireGroupUpdating(_context, new GroupSetPreEventArgs(group));
			if (!_context.Error.HasErrors)
			{
				storePostMethodsToFire.AddPostMethod(SecurityEventManager.SecurityPostEventMethods.FireGroupUpdated, new GroupSetPostEventArgs(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(group.SecurityGroups, "WSEC_GRP_UID")));
				PSPermissionSynchronizer permissionSynchronizerForGroup = GetPermissionSynchronizerForGroup(group);
				_context.Dal.BeginTransaction();
				try
				{
					_context.Dal.Operational.Admin.SetGroups(group);
					SetGroupDetails(group);
					_context.Dal.CommitTransaction();
				}
				catch
				{
					_context.Dal.RollbackTransaction();
					throw;
				}
				permissionSynchronizerForGroup.QueueSynchronizeUsers();
				storePostMethodsToFire.FireAllStoredPostMethods();
			}
		}
	}

	private void ComputeAffectedChangesForGroup(Guid groupUid, SecurityGroupsDataSet dsGroupBefore, SecurityGroupsDataSet dsGroupAfter, ref bool syncPWA, ref bool syncProjectSites, ref ISet<Guid> affectedUsers)
	{
		ISet<Guid> set = ExtractGroupMembersFromGroup(groupUid, dsGroupBefore);
		ISet<Guid> other = ExtractGroupMembersFromGroup(groupUid, dsGroupAfter);
		ISet<PermissionInfo> set2 = ExtractSyncSensitiveGlobalPermissionsFromGroup(groupUid, dsGroupBefore);
		ISet<PermissionInfo> set3 = ExtractSyncSensitiveGlobalPermissionsFromGroup(groupUid, dsGroupAfter);
		ISet<PermissionInfo> set4 = ExtractSyncSensitiveCategoryPermissions(groupUid, dsGroupBefore);
		ISet<PermissionInfo> set5 = ExtractSyncSensitiveCategoryPermissions(groupUid, dsGroupAfter);
		set2.SymmetricExceptWith(set3);
		set4.SymmetricExceptWith(set5);
		bool flag = set2.Count > 0;
		bool flag2 = set4.Count > 0;
		bool flag3 = set2.Any((PermissionInfo info) => info.PermUid == PSSecurityGlobalPermission.ManageWindowsSharePointServices);
		if (flag || flag2)
		{
			set.UnionWith(other);
		}
		else
		{
			set.SymmetricExceptWith(other);
			flag3 |= set3.Any((PermissionInfo info) => info.PermUid == PSSecurityGlobalPermission.ManageWindowsSharePointServices);
		}
		affectedUsers.UnionWith(set);
		syncPWA |= flag || (set.Count > 0 && set3.Count > 0);
		syncProjectSites |= flag2 || (set.Count > 0 && set5.Count > 0) || flag3;
	}

	private ISet<Guid> ExtractGroupMembersFromGroup(Guid groupUid, SecurityGroupsDataSet dsGroup)
	{
		if (dsGroup != null)
		{
			return (from r in dsGroup.GroupMembers.Rows.OfType<SecurityGroupsDataSet.GroupMembersRow>()
				where r.WSEC_GRP_UID == groupUid
				select r.RES_UID).ToSet();
		}
		return new HashSet<Guid>();
	}

	private ISet<PermissionInfo> ExtractSyncSensitiveGlobalPermissionsFromGroup(Guid groupUid, SecurityGroupsDataSet dsGroup)
	{
		if (dsGroup != null)
		{
			return (from r in dsGroup.GlobalPermissions.OfType<SecurityGroupsDataSet.GlobalPermissionsRow>()
				where r.WSEC_GRP_UID == groupUid && PSPermissionSynchronizer.SensitiveGlobalPermissions.Contains(r.WSEC_FEA_ACT_UID)
				select new PermissionInfo(r.WSEC_FEA_ACT_UID, r.WSEC_ALLOW, r.WSEC_DENY)).ToSet();
		}
		return new HashSet<PermissionInfo>();
	}

	private ISet<PermissionInfo> ExtractSyncSensitiveCategoryPermissions(Guid groupUid, SecurityGroupsDataSet dsGroup)
	{
		return (from r in dsGroup.CategoryPermissions.OfType<SecurityGroupsDataSet.CategoryPermissionsRow>()
			where r.WSEC_GRP_UID == groupUid && PSPermissionSynchronizer.SensitiveCategoryPermissions.Contains(r.WSEC_FEA_ACT_UID)
			select new PermissionInfo(r.WSEC_FEA_ACT_UID, r.WSEC_ALLOW, r.WSEC_DENY)).ToSet();
	}

	private PSPermissionSynchronizer GetPermissionSynchronizerForGroup(SecurityGroupsDataSet group)
	{
		ISet<Guid> affectedUsers = new HashSet<Guid>();
		bool syncPWA = false;
		bool syncProjectSites = false;
		foreach (SecurityGroupsDataSet.SecurityGroupsRow securityGroup in group.SecurityGroups)
		{
			SecurityGroupsDataSet dsGroupBefore = _context.Dal.Operational.Admin.ReadGroup(securityGroup.WSEC_GRP_UID);
			ComputeAffectedChangesForGroup(securityGroup.WSEC_GRP_UID, dsGroupBefore, group, ref syncPWA, ref syncProjectSites, ref affectedUsers);
		}
		return new PSPermissionSynchronizer(_context, syncPWA, syncProjectSites, affectedUsers);
	}

	private PSPermissionSynchronizer GetPermissionSynchronizerForCategory(SecurityCategoriesDataSet category)
	{
		ISet<Guid> affectedUsers = new HashSet<Guid>();
		bool syncProjectSites = false;
		foreach (SecurityCategoriesDataSet.SecurityCategoriesRow securityCategory in category.SecurityCategories)
		{
			SecurityCategoriesDataSet originalCategory = _context.Dal.Operational.Admin.ReadCategory(securityCategory.WSEC_CAT_UID);
			ComputeAffectedChangesForCategory(securityCategory.WSEC_CAT_UID, originalCategory, category, ref syncProjectSites, ref affectedUsers);
		}
		return new PSPermissionSynchronizer(_context, shouldSyncPWA: false, syncProjectSites, affectedUsers);
	}

	private PSPermissionSynchronizer GetPermissionSynchronizerForProjectCategory(SecurityProjectCategoriesDataSet projectCategory)
	{
		ComputeAffectedChangesForProjectCategory(projectCategory, out var affectedUsers, out var affectedProjects);
		return new PSProjectPermissionSynchronizer(_context, affectedUsers.Count > 0, affectedUsers, affectedProjects);
	}

	private void ComputeAffectedChangesForCategory(Guid catUid, SecurityCategoriesDataSet originalCategory, SecurityCategoriesDataSet category, ref bool syncProjectSites, ref ISet<Guid> affectedUsers)
	{
		ISet<Guid> set = ExtractRelatedUsersFromCategory(catUid, originalCategory);
		ISet<Guid> other = ExtractRelatedUsersFromCategory(catUid, category);
		ISet<PermissionInfo> set2 = ExtractSyncSensitiveCategoryPermissions(catUid, originalCategory);
		ISet<PermissionInfo> set3 = ExtractSyncSensitiveCategoryPermissions(catUid, category);
		set2.SymmetricExceptWith(set3);
		bool flag = set2.Count > 0;
		ISet<Guid> set4 = ExtractProjectUidsFromCategory(catUid, originalCategory);
		ISet<Guid> other2 = ExtractProjectUidsFromCategory(catUid, category);
		set4.SymmetricExceptWith(other2);
		bool flag2 = set4.Any();
		if (flag2 || flag)
		{
			set.UnionWith(other);
		}
		else
		{
			set.SymmetricExceptWith(other);
		}
		syncProjectSites |= flag2 || flag || (set.Count > 0 && set3.Count > 0);
		affectedUsers.UnionWith(set);
	}

	private void ComputeAffectedChangesForProjectCategory(SecurityProjectCategoriesDataSet projectCategory, out ISet<Guid> affectedUsers, out ISet<Guid> affectedProjects)
	{
		IEnumerable<Guid> enumerable = (from r in projectCategory.GroupPermissions.OfType<SecurityProjectCategoriesDataSet.GroupPermissionsRow>()
			where PermissionRowSensitiveToPermissionSync(r)
			select (r.RowState != DataRowState.Added && r.RowState != DataRowState.Modified) ? r.Field<Guid>("WSEC_GRP_UID", DataRowVersion.Original) : r.WSEC_GRP_UID).Distinct().ToArray();
		IEnumerable<Guid> enumerable2 = (from r in projectCategory.UserPermissions.OfType<SecurityProjectCategoriesDataSet.UserPermissionsRow>()
			where PermissionRowSensitiveToPermissionSync(r)
			select (r.RowState != DataRowState.Added && r.RowState != DataRowState.Modified) ? r.Field<Guid>("RES_UID", DataRowVersion.Original) : r.RES_UID).ToArray();
		IEnumerable<Guid> first = from pc in projectCategory.ProjectCategories.Rows.OfType<SecurityProjectCategoriesDataSet.ProjectCategoriesRow>()
			join ur in projectCategory.UserRelations.Rows.OfType<SecurityProjectCategoriesDataSet.UserRelationsRow>() on pc.WSEC_CAT_UID equals (ur.RowState != DataRowState.Deleted) ? ur.WSEC_CAT_UID : ur.Field<Guid>("WSEC_CAT_UID", DataRowVersion.Original)
			join u in enumerable2 on (ur.RowState != DataRowState.Deleted) ? ur.RES_UID : ur.Field<Guid>("RES_UID", DataRowVersion.Original) equals u
			select pc.PROJ_UID;
		IEnumerable<Guid> second = from pc in projectCategory.ProjectCategories.Rows.OfType<SecurityProjectCategoriesDataSet.ProjectCategoriesRow>()
			join gr in projectCategory.GroupRelations.Rows.OfType<SecurityProjectCategoriesDataSet.GroupRelationsRow>() on pc.WSEC_CAT_UID equals (gr.RowState != DataRowState.Deleted) ? gr.WSEC_CAT_UID : gr.Field<Guid>("WSEC_CAT_UID", DataRowVersion.Original)
			join g in enumerable on (gr.RowState != DataRowState.Deleted) ? gr.WSEC_GRP_UID : gr.Field<Guid>("WSEC_GRP_UID", DataRowVersion.Original) equals g
			select pc.PROJ_UID;
		affectedProjects = first.Union(second).ToSet();
		DataSet dataSet = (enumerable.Any() ? _context.Dal.Operational.Admin.ReadGroupMembersForGroups(enumerable.ToSet()) : null);
		if (dataSet == null)
		{
			affectedUsers = enumerable2.ToSet();
			return;
		}
		affectedUsers = (from r in dataSet.Tables[0].Rows.OfType<DataRow>()
			select PSDataTable.GetColumnAsGuid(r, "RES_UID")).Union(enumerable2).ToSet();
	}

	private bool PermissionRowSensitiveToPermissionSync(DataRow r)
	{
		ULS.ShipAssertTag(1595103u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, r is SecurityProjectCategoriesDataSet.UserPermissionsRow || r is SecurityProjectCategoriesDataSet.GroupPermissionsRow, "PermissionRowSensitiveToPermissionSync: Only accepts DataRow of type SecurityProjectCategoriesDataSet.UserPermissionsRow or SecurityProjectCategoriesDataSet.GroupPermissionsRow");
		if ((r.RowState != DataRowState.Added && r.RowState != DataRowState.Modified) || !PSPermissionSynchronizer.SensitiveCategoryPermissions.Contains(r.Field<Guid>("WSEC_FEA_ACT_UID")))
		{
			if (r.RowState == DataRowState.Deleted)
			{
				return PSPermissionSynchronizer.SensitiveCategoryPermissions.Contains(r.Field<Guid>("WSEC_FEA_ACT_UID", DataRowVersion.Original));
			}
			return false;
		}
		return true;
	}

	private ISet<Guid> ExtractRelatedUsersFromCategory(Guid catUid, SecurityCategoriesDataSet category)
	{
		if (category != null)
		{
			return (from r in category.UserRelations.Rows.OfType<SecurityCategoriesDataSet.UserRelationsRow>()
				where r.WSEC_CAT_UID == catUid
				select r.RES_UID).Union(ExtractRelatedGroupMembersFromCategory(catUid, category)).ToSet();
		}
		return new HashSet<Guid>();
	}

	private IEnumerable<Guid> ExtractRelatedGroupMembersFromCategory(Guid catUid, SecurityCategoriesDataSet category)
	{
		IEnumerable<Guid> enumerable = from r in category.GroupRelations.Rows.OfType<SecurityCategoriesDataSet.GroupRelationsRow>()
			where r.WSEC_CAT_UID == catUid
			select r.WSEC_GRP_UID;
		DataSet dataSet = (enumerable.Any() ? _context.Dal.Operational.Admin.ReadGroupMembersForGroups(enumerable.ToSet()) : null);
		if (dataSet != null)
		{
			return from r in dataSet.Tables[0].Rows.OfType<DataRow>()
				select PSDataTable.GetColumnAsGuid(r, "RES_UID");
		}
		return new HashSet<Guid>();
	}

	private ISet<PermissionInfo> ExtractSyncSensitiveCategoryPermissions(Guid catUid, SecurityCategoriesDataSet category)
	{
		IEnumerable<PermissionInfo> first = from r in category.GroupPermissions.OfType<SecurityCategoriesDataSet.GroupPermissionsRow>()
			where r.WSEC_CAT_UID == catUid
			select new PermissionInfo(r.WSEC_FEA_ACT_UID, r.WSEC_ALLOW, r.WSEC_DENY);
		IEnumerable<PermissionInfo> second = from r in category.UserPermissions.OfType<SecurityCategoriesDataSet.UserPermissionsRow>()
			where r.WSEC_CAT_UID == catUid
			select new PermissionInfo(r.WSEC_FEA_ACT_UID, r.WSEC_ALLOW, r.WSEC_DENY);
		if (category != null)
		{
			return (from p in first.Union(second)
				where PSPermissionSynchronizer.SensitiveCategoryPermissions.Contains(p.PermUid)
				select p).ToSet();
		}
		return new HashSet<PermissionInfo>();
	}

	private ISet<Guid> ExtractProjectUidsFromCategory(Guid catUid, SecurityCategoriesDataSet category)
	{
		if (category != null)
		{
			return (from r in category.SecurityCategoryObjects.OfType<SecurityCategoriesDataSet.SecurityCategoryObjectsRow>()
				where r.WSEC_CAT_UID == catUid && r.WSEC_OBJ_TYPE_UID == PSSecurityObjectType.Project
				select r.WSEC_OBJ_UID).ToSet();
		}
		return new HashSet<Guid>();
	}

	private void SetGroupDetails(SecurityGroupsDataSet group)
	{
		AdminDal admin = _context.Dal.Operational.Admin;
		foreach (SecurityGroupsDataSet.SecurityGroupsRow securityGroup in group.SecurityGroups)
		{
			Guid wSEC_GRP_UID = securityGroup.WSEC_GRP_UID;
			admin.DeleteGroupCategoryPermissionsAll(wSEC_GRP_UID);
			admin.DeleteGroupGlobalPermissionsAll(wSEC_GRP_UID);
			admin.DeleteGroupCategoryRelationsAll(wSEC_GRP_UID);
			admin.DeleteGroupMembersAll(wSEC_GRP_UID);
			Guid[] relations = PSDBUtility.ExtractArrayOfSpecificKeysFromDataRows(group.SecurityPrincipleCategoryRelations.Select("WSEC_GRP_UID='" + wSEC_GRP_UID.ToString(string.Empty, CultureInfo.InvariantCulture) + "'"), "WSEC_CAT_UID");
			admin.CreateGroupCategoryRelations(relations, wSEC_GRP_UID);
			Guid[] members = PSDBUtility.ExtractArrayOfSpecificKeysFromDataRows(group.GroupMembers.Select("WSEC_GRP_UID='" + wSEC_GRP_UID.ToString(string.Empty, CultureInfo.InvariantCulture) + "'"), "RES_UID");
			admin.CreateGroupMembers(members, wSEC_GRP_UID);
		}
		admin.CreateGroupGlobalPermissions(group.GlobalPermissions);
		admin.CreateGroupCategoryPermissions(group.CategoryPermissions);
	}

	private static Dictionary<Guid, object> AppendGuidArrayToDictionary(Guid[] guids, Dictionary<Guid, object> dict)
	{
		if (guids != null)
		{
			foreach (Guid key in guids)
			{
				dict[key] = null;
			}
		}
		return dict;
	}

	private void ValidateItems(DataTable tbl, DataColumn col, Dictionary<Guid, object> existing, PSErrorID errToThrow)
	{
		if (tbl != null)
		{
			ValidateItemsInternal(tbl.Rows, col, existing, errToThrow);
		}
	}

	private void ValidateItems(DataRow[] rws, DataColumn col, Dictionary<Guid, object> existing, PSErrorID errToThrow)
	{
		if (rws != null)
		{
			ValidateItemsInternal(rws, col, existing, errToThrow);
		}
	}

	private void ValidateItemsInternal(IEnumerable rows, DataColumn col, Dictionary<Guid, object> existing, PSErrorID errToThrow)
	{
		foreach (DataRow row in rows)
		{
			if (row.RowState != DataRowState.Deleted && !existing.ContainsKey((Guid)row[col]))
			{
				_context.Error.AddRowErrorTag(947153260u, ULSCat.msoulscat_PS_Administration, row, errToThrow, col.ColumnName, row[col]);
			}
		}
	}

	public void ValidateCategoryDataSet(SecurityCategoriesDataSet categories)
	{
		Dictionary<Guid, object> allCategoryPermGuids = AllCategoryPermGuids;
		Dictionary<Guid, object> dict = new Dictionary<Guid, object>();
		Dictionary<Guid, object> allGroupGuids = AllGroupGuids;
		Dictionary<Guid, object> allUserGuids = AllUserGuids;
		Dictionary<Guid, object> allResourceGuids = AllResourceGuids;
		Dictionary<Guid, object> allProjectGuids = AllProjectGuids;
		Dictionary<Guid, object> allObjectTypeGuids = AllObjectTypeGuids;
		dict = AppendGuidArrayToDictionary(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(categories.SecurityCategories, categories.SecurityCategories.WSEC_CAT_UIDColumn.ColumnName), dict);
		ValidateItems(categories.SecurityCategoryRules, categories.SecurityCategoryRules.WSEC_CAT_UIDColumn, dict, PSErrorID.SecurityInvalidCategoryUidRef);
		ValidateItems(categories.SecurityCategoryRules, categories.SecurityCategoryRules.WSEC_OBJ_TYPE_UIDColumn, allObjectTypeGuids, PSErrorID.SecurityInvalidObjectType);
		ValidateItems(categories.GroupRelations, categories.GroupRelations.WSEC_CAT_UIDColumn, dict, PSErrorID.SecurityInvalidCategoryUidRef);
		ValidateItems(categories.GroupRelations, categories.GroupRelations.WSEC_GRP_UIDColumn, allGroupGuids, PSErrorID.SecurityInvalidGroupUidRef);
		ValidateItems(categories.UserRelations, categories.UserRelations.WSEC_CAT_UIDColumn, dict, PSErrorID.SecurityInvalidCategoryUidRef);
		ValidateItems(categories.UserRelations, categories.UserRelations.RES_UIDColumn, allUserGuids, PSErrorID.SecurityInvalidUserUidRef);
		ValidateItems(categories.UserPermissions, categories.UserPermissions.WSEC_CAT_UIDColumn, dict, PSErrorID.SecurityInvalidCategoryUidRef);
		ValidateItems(categories.UserPermissions, categories.UserPermissions.WSEC_FEA_ACT_UIDColumn, allCategoryPermGuids, PSErrorID.SecurityInvalidCategoryPermissionUidRef);
		ValidateItems(categories.UserPermissions, categories.UserPermissions.RES_UIDColumn, allUserGuids, PSErrorID.SecurityInvalidUserUidRef);
		ValidateItems(categories.GroupPermissions, categories.GroupPermissions.WSEC_CAT_UIDColumn, dict, PSErrorID.SecurityInvalidCategoryUidRef);
		ValidateItems(categories.GroupPermissions, categories.GroupPermissions.WSEC_FEA_ACT_UIDColumn, allCategoryPermGuids, PSErrorID.SecurityInvalidCategoryPermissionUidRef);
		ValidateItems(categories.GroupPermissions, categories.GroupPermissions.WSEC_GRP_UIDColumn, allGroupGuids, PSErrorID.SecurityInvalidGroupUidRef);
		ValidateItems(categories.SecurityCategoryObjects, categories.SecurityCategoryObjects.WSEC_CAT_UIDColumn, dict, PSErrorID.SecurityInvalidCategoryUidRef);
		ValidateItems(categories.SecurityCategoryObjects, categories.SecurityCategoryObjects.WSEC_OBJ_TYPE_UIDColumn, allObjectTypeGuids, PSErrorID.SecurityInvalidObjectType);
		ValidateItems(categories.SecurityCategoryObjects.Select(string.Concat("WSEC_OBJ_TYPE_UID='", PSSecurityObjectType.Resource, "'")), categories.SecurityCategoryObjects.WSEC_OBJ_UIDColumn, allResourceGuids, PSErrorID.SecurityInvalidResourceUidRef);
		ValidateItems(categories.SecurityCategoryObjects.Select(string.Concat("WSEC_OBJ_TYPE_UID='", PSSecurityObjectType.Project, "'")), categories.SecurityCategoryObjects.WSEC_OBJ_UIDColumn, allProjectGuids, PSErrorID.SecurityInvalidProjectUidRef);
	}

	public void ValidateProjectCategoryDataSetForInsertOnly(SecurityProjectCategoriesDataSet categories, out Dictionary<Guid, SecurityCategoryChanges> categoriesChanges)
	{
		categoriesChanges = null;
		if (categories == null)
		{
			_context.Error.AddGeneralErrorTag(1920493679u, ULSCat.msoulscat_PS_ProjectSecurity, "categories", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		if (categories.ProjectCategories == null)
		{
			_context.Error.AddGeneralErrorTag(1702179940u, ULSCat.msoulscat_PS_ProjectSecurity, "categories", PSErrorID.GeneralDataTableCannotBeNull);
			return;
		}
		if (categories.ProjectCategories.Count < 1)
		{
			_context.Error.AddGeneralErrorTag(1920493680u, ULSCat.msoulscat_PS_ProjectSecurity, $"No new project categories found.", PSErrorID.GeneralInvalidObject, "SecurityProjectCategoriesDataSet");
			return;
		}
		Validation.CheckDataRowStatesForCreate(categories, _context);
		if (_context.Error.HasErrors)
		{
			return;
		}
		Validation.EnsureDataFieldsNotNull(categories.ProjectCategories, new string[1] { "WSEC_CAT_UID" }, new PSErrorID[1] { PSErrorID.SecurityInvalidCategoryUidRef }, _context);
		if (_context.Error.HasErrors)
		{
			return;
		}
		Dictionary<Guid, object> allProjectCategoryPermGuids = AllProjectCategoryPermGuids;
		Dictionary<Guid, object> allGroupGuids = AllGroupGuids;
		Dictionary<Guid, object> allUserGuids = AllUserGuids;
		Dictionary<Guid, object> allProjectGuids = AllProjectGuids;
		Dictionary<Guid, object> dictionary = new Dictionary<Guid, object>();
		foreach (SecurityProjectCategoriesDataSet.ProjectCategoriesRow projectCategory in categories.ProjectCategories)
		{
			if (projectCategory.RowState == DataRowState.Added)
			{
				dictionary.Add(projectCategory.WSEC_CAT_UID, null);
			}
		}
		Validation.EnsureDataRowsMatchKeys(categories.ProjectCategories, categories.ProjectCategories.PROJ_UIDColumn, allProjectGuids, new DataRowState[1] { DataRowState.Added }, _context, PSErrorID.SecurityInvalidProjectUidRef);
		Validation.EnsureDataRowsMatchKeys(categories.GroupRelations, categories.GroupRelations.WSEC_CAT_UIDColumn, dictionary, new DataRowState[1] { DataRowState.Added }, _context, PSErrorID.SecurityInvalidCategoryUidRef);
		Validation.EnsureDataRowsMatchKeys(categories.GroupRelations, categories.GroupRelations.WSEC_GRP_UIDColumn, allGroupGuids, new DataRowState[1] { DataRowState.Added }, _context, PSErrorID.SecurityInvalidGroupUidRef);
		Validation.EnsureDataRowsMatchKeys(categories.UserRelations, categories.UserRelations.WSEC_CAT_UIDColumn, dictionary, new DataRowState[1] { DataRowState.Added }, _context, PSErrorID.SecurityInvalidCategoryUidRef);
		Validation.EnsureDataRowsMatchKeys(categories.UserRelations, categories.UserRelations.RES_UIDColumn, allUserGuids, new DataRowState[1] { DataRowState.Added }, _context, PSErrorID.SecurityInvalidUserUidRef);
		Validation.EnsureDataRowsMatchKeys(categories.GroupPermissions, categories.GroupPermissions.WSEC_CAT_UIDColumn, dictionary, new DataRowState[1] { DataRowState.Added }, _context, PSErrorID.SecurityInvalidCategoryUidRef);
		Validation.EnsureDataRowsMatchKeys(categories.GroupPermissions, categories.GroupPermissions.WSEC_GRP_UIDColumn, allGroupGuids, new DataRowState[1] { DataRowState.Added }, _context, PSErrorID.SecurityInvalidGroupUidRef);
		Validation.EnsureDataRowsMatchKeys(categories.GroupPermissions, categories.GroupPermissions.WSEC_FEA_ACT_UIDColumn, allProjectCategoryPermGuids, new DataRowState[1] { DataRowState.Added }, _context, PSErrorID.SecurityInvalidProjectCategoryPermissionUidRef);
		Validation.EnsureDataRowsMatchKeys(categories.UserPermissions, categories.UserPermissions.WSEC_CAT_UIDColumn, dictionary, new DataRowState[1] { DataRowState.Added }, _context, PSErrorID.SecurityInvalidCategoryUidRef);
		Validation.EnsureDataRowsMatchKeys(categories.UserPermissions, categories.UserPermissions.RES_UIDColumn, allUserGuids, new DataRowState[1] { DataRowState.Added }, _context, PSErrorID.SecurityInvalidUserUidRef);
		Validation.EnsureDataRowsMatchKeys(categories.UserPermissions, categories.UserPermissions.WSEC_FEA_ACT_UIDColumn, allProjectCategoryPermGuids, new DataRowState[1] { DataRowState.Added }, _context, PSErrorID.SecurityInvalidProjectCategoryPermissionUidRef);
		if (_context.Error.HasErrors)
		{
			return;
		}
		ValidateCategoryUidsUnique(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(categories.ProjectCategories, "WSEC_CAT_UID", includeFromAddedRows: true, includeFromModifiedRows: false, includeFromDeletedRows: false, includeFromUnchangedRows: false));
		if (_context.Error.HasErrors)
		{
			return;
		}
		Guid[] arrayGuids = PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(categories.ProjectCategories, "WSEC_CAT_UID", includeFromAddedRows: true, includeFromModifiedRows: false, includeFromDeletedRows: false, includeFromUnchangedRows: false);
		SecurityProjectCategoriesDataSet securityProjectCategoriesDataSet = _context.Dal.Operational.Admin.ReadProjectCategorySummaryByProjList(PSDBUtility.GuidArrayToCommaDelimitedString(arrayGuids));
		if (securityProjectCategoriesDataSet.ProjectCategories.Count > 0)
		{
			Dictionary<Guid, object> dictionary2 = new Dictionary<Guid, object>();
			foreach (SecurityProjectCategoriesDataSet.ProjectCategoriesRow projectCategory2 in securityProjectCategoriesDataSet.ProjectCategories)
			{
				dictionary2.Add(projectCategory2.PROJ_UID, null);
			}
			{
				foreach (SecurityProjectCategoriesDataSet.ProjectCategoriesRow projectCategory3 in categories.ProjectCategories)
				{
					if (dictionary2.ContainsKey(projectCategory3.PROJ_UID))
					{
						_context.Error.AddRowErrorTag(1920493681u, ULSCat.msoulscat_PS_ProjectSecurity, projectCategory3, PSErrorID.SecurityCategoryProjectAlreadyHasSecurityProjectCategory);
					}
				}
				return;
			}
		}
		ValidateAndPrepareProjectCategoryRelationsAndPermissions(categories, requireMatchingRelationForPermission: true, out categoriesChanges);
	}

	public void ValidateProjectCategoryDataSetForInsertUpdateDelete(SecurityProjectCategoriesDataSet categories, out Dictionary<Guid, SecurityCategoryChanges> categoriesChanges)
	{
		categoriesChanges = null;
		if (categories == null)
		{
			_context.Error.AddGeneralErrorTag(1920493685u, ULSCat.msoulscat_PS_ProjectSecurity, "categories", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		if (categories.ProjectCategories == null)
		{
			_context.Error.AddGeneralErrorTag(1702179941u, ULSCat.msoulscat_PS_ProjectSecurity, "categories", PSErrorID.GeneralDataTableCannotBeNull);
			return;
		}
		if (categories.ProjectCategories.Count < 1)
		{
			_context.Error.AddGeneralErrorTag(1920493686u, ULSCat.msoulscat_PS_ProjectSecurity, $"No changed project categories found in the dataset.", PSErrorID.GeneralInvalidObject, "SecurityProjectCategoriesDataSet");
			return;
		}
		Validation.EnsureDataRowsNotInState(categories.ProjectCategories, new DataRowState[1] { DataRowState.Modified }, _context, PSErrorID.SecurityCannotModifyCoreProjectCategoryDataInUpdate);
		Validation.EnsureDataRowsNotInState(categories.GroupRelations, new DataRowState[1] { DataRowState.Modified }, _context, PSErrorID.SecurityProjectCategoryEntitiesDoNotAllowInPlaceChanges);
		Validation.EnsureDataRowsNotInState(categories.UserRelations, new DataRowState[1] { DataRowState.Modified }, _context, PSErrorID.SecurityProjectCategoryEntitiesDoNotAllowInPlaceChanges);
		Validation.EnsureDataRowsNotInState(categories.GroupPermissions, new DataRowState[1] { DataRowState.Modified }, _context, PSErrorID.SecurityProjectCategoryEntitiesDoNotAllowInPlaceChanges);
		Validation.EnsureDataRowsNotInState(categories.UserPermissions, new DataRowState[1] { DataRowState.Modified }, _context, PSErrorID.SecurityProjectCategoryEntitiesDoNotAllowInPlaceChanges);
		Dictionary<Guid, object> allProjectCategoryGuids = AllProjectCategoryGuids;
		Dictionary<Guid, object> allProjectCategoryPermGuids = AllProjectCategoryPermGuids;
		Dictionary<Guid, object> allGroupGuids = AllGroupGuids;
		Dictionary<Guid, object> allUserGuids = AllUserGuids;
		Dictionary<Guid, object> allProjectGuids = AllProjectGuids;
		Dictionary<Guid, object> dictionary = new Dictionary<Guid, object>();
		foreach (SecurityProjectCategoriesDataSet.ProjectCategoriesRow projectCategory in categories.ProjectCategories)
		{
			dictionary.Add(projectCategory.WSEC_CAT_UID, null);
		}
		Validation.EnsureDataRowsMatchKeys(categories.ProjectCategories, categories.ProjectCategories.WSEC_CAT_UIDColumn, allProjectCategoryGuids, new DataRowState[2]
		{
			DataRowState.Deleted,
			DataRowState.Unchanged
		}, _context, PSErrorID.SecurityInvalidCategoryUidRef);
		Validation.EnsureDataRowsMatchKeys(categories.ProjectCategories, categories.ProjectCategories.PROJ_UIDColumn, allProjectGuids, new DataRowState[3]
		{
			DataRowState.Added,
			DataRowState.Deleted,
			DataRowState.Unchanged
		}, _context, PSErrorID.SecurityInvalidProjectUidRef);
		Validation.EnsureDataRowsMatchKeys(categories.GroupRelations, categories.GroupRelations.WSEC_CAT_UIDColumn, dictionary, new DataRowState[2]
		{
			DataRowState.Added,
			DataRowState.Deleted
		}, _context, PSErrorID.SecurityInvalidCategoryUidRef);
		Validation.EnsureDataRowsMatchKeys(categories.GroupRelations, categories.GroupRelations.WSEC_GRP_UIDColumn, allGroupGuids, new DataRowState[2]
		{
			DataRowState.Added,
			DataRowState.Deleted
		}, _context, PSErrorID.SecurityInvalidGroupUidRef);
		Validation.EnsureDataRowsMatchKeys(categories.UserRelations, categories.UserRelations.WSEC_CAT_UIDColumn, dictionary, new DataRowState[2]
		{
			DataRowState.Added,
			DataRowState.Deleted
		}, _context, PSErrorID.SecurityInvalidCategoryUidRef);
		Validation.EnsureDataRowsMatchKeys(categories.UserRelations, categories.UserRelations.RES_UIDColumn, allUserGuids, new DataRowState[2]
		{
			DataRowState.Added,
			DataRowState.Deleted
		}, _context, PSErrorID.SecurityInvalidUserUidRef);
		Validation.EnsureDataRowsMatchKeys(categories.GroupPermissions, categories.GroupPermissions.WSEC_CAT_UIDColumn, dictionary, new DataRowState[2]
		{
			DataRowState.Added,
			DataRowState.Deleted
		}, _context, PSErrorID.SecurityInvalidCategoryUidRef);
		Validation.EnsureDataRowsMatchKeys(categories.GroupPermissions, categories.GroupPermissions.WSEC_GRP_UIDColumn, allGroupGuids, new DataRowState[2]
		{
			DataRowState.Added,
			DataRowState.Deleted
		}, _context, PSErrorID.SecurityInvalidGroupUidRef);
		Validation.EnsureDataRowsMatchKeys(categories.GroupPermissions, categories.GroupPermissions.WSEC_FEA_ACT_UIDColumn, allProjectCategoryPermGuids, new DataRowState[2]
		{
			DataRowState.Added,
			DataRowState.Deleted
		}, _context, PSErrorID.SecurityInvalidProjectCategoryPermissionUidRef);
		Validation.EnsureDataRowsMatchKeys(categories.UserPermissions, categories.UserPermissions.WSEC_CAT_UIDColumn, dictionary, new DataRowState[2]
		{
			DataRowState.Added,
			DataRowState.Deleted
		}, _context, PSErrorID.SecurityInvalidCategoryUidRef);
		Validation.EnsureDataRowsMatchKeys(categories.UserPermissions, categories.UserPermissions.RES_UIDColumn, allUserGuids, new DataRowState[2]
		{
			DataRowState.Added,
			DataRowState.Deleted
		}, _context, PSErrorID.SecurityInvalidUserUidRef);
		Validation.EnsureDataRowsMatchKeys(categories.UserPermissions, categories.UserPermissions.WSEC_FEA_ACT_UIDColumn, allProjectCategoryPermGuids, new DataRowState[2]
		{
			DataRowState.Added,
			DataRowState.Deleted
		}, _context, PSErrorID.SecurityInvalidProjectCategoryPermissionUidRef);
		if (!_context.Error.HasErrors)
		{
			ValidateAndPrepareProjectCategoryRelationsAndPermissions(categories, requireMatchingRelationForPermission: false, out categoriesChanges);
		}
	}

	private void ValidateAndPrepareProjectCategoryRelationsAndPermissions(SecurityProjectCategoriesDataSet categories, bool requireMatchingRelationForPermission, out Dictionary<Guid, SecurityCategoryChanges> categoriesChanges)
	{
		categoriesChanges = new Dictionary<Guid, SecurityCategoryChanges>();
		foreach (SecurityProjectCategoriesDataSet.ProjectCategoriesRow projectCategory in categories.ProjectCategories)
		{
			if (projectCategory.RowState == DataRowState.Added || projectCategory.RowState == DataRowState.Deleted || projectCategory.RowState == DataRowState.Unchanged)
			{
				Guid key = ((projectCategory.RowState != DataRowState.Deleted) ? projectCategory.WSEC_CAT_UID : ((Guid)projectCategory["WSEC_CAT_UID", DataRowVersion.Original]));
				SecurityCategoryChanges value = new SecurityCategoryChanges(projectCategory.RowState);
				categoriesChanges.Add(key, value);
			}
		}
		PrepareSecurityCategoryRelationTable(categories.UserRelations, categoriesChanges, Microsoft.Office.Project.Server.Library.Security.SecurityPrincipalType.User, "RES_UID");
		PrepareSecurityCategoryRelationTable(categories.GroupRelations, categoriesChanges, Microsoft.Office.Project.Server.Library.Security.SecurityPrincipalType.Group, "WSEC_GRP_UID");
		PrepareSecurityCategoryPermissionTable(categories.UserPermissions, categoriesChanges, Microsoft.Office.Project.Server.Library.Security.SecurityPrincipalType.User, "RES_UID", requireMatchingRelationForPermission);
		PrepareSecurityCategoryPermissionTable(categories.GroupPermissions, categoriesChanges, Microsoft.Office.Project.Server.Library.Security.SecurityPrincipalType.Group, "WSEC_GRP_UID", requireMatchingRelationForPermission);
	}

	private void PrepareSecurityCategoryRelationTable(DataTable relationsTable, Dictionary<Guid, SecurityCategoryChanges> categoriesChanges, Microsoft.Office.Project.Server.Library.Security.SecurityPrincipalType principalType, string principalColumnName)
	{
		for (int num = relationsTable.Rows.Count - 1; num >= 0; num--)
		{
			DataRow dataRow = relationsTable.Rows[num];
			if (dataRow.RowState != DataRowState.Added && dataRow.RowState != DataRowState.Deleted)
			{
				relationsTable.Rows.Remove(dataRow);
				continue;
			}
			DataRowVersion version = ((dataRow.RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Default);
			Guid key = (Guid)dataRow["WSEC_CAT_UID", version];
			Guid guid = (Guid)dataRow[principalColumnName, version];
			if (!categoriesChanges.TryGetValue(key, out var value))
			{
				_context.Error.AddRowErrorTag(909469543u, ULSCat.msoulscat_PS_ProjectSecurity, dataRow, PSErrorID.SecurityInvalidCategoryUidRef);
				continue;
			}
			if (value.RelationChanges.ContainsKey(guid))
			{
				_context.Error.AddRowErrorTag(1920494195u, ULSCat.msoulscat_PS_ProjectSecurity, dataRow, PSErrorID.SecurityCategoryCannotHaveDuplicateUserOrGroupUidsForRelation);
				continue;
			}
			if (value.State == DataRowState.Added)
			{
				if (dataRow.RowState == DataRowState.Deleted)
				{
					_context.Error.AddRowErrorTag(1920494456u, ULSCat.msoulscat_PS_ProjectSecurity, dataRow, PSErrorID.SecurityCategoryCannotDeleteRelationForNewlyAddedCategory);
					continue;
				}
			}
			else if (value.State == DataRowState.Deleted)
			{
				if (dataRow.RowState == DataRowState.Added)
				{
					_context.Error.AddRowErrorTag(1920494709u, ULSCat.msoulscat_PS_ProjectSecurity, dataRow, PSErrorID.SecurityCategoryCannotAddRelationForDeletedCategory);
					break;
				}
				if (dataRow.RowState == DataRowState.Deleted)
				{
					relationsTable.Rows.Remove(dataRow);
					continue;
				}
			}
			SecurityCategoryRelationChange value2 = new SecurityCategoryRelationChange(principalType, guid, dataRow.RowState);
			value.RelationChanges.Add(guid, value2);
		}
	}

	private void PrepareSecurityCategoryPermissionTable(DataTable permissionsTable, Dictionary<Guid, SecurityCategoryChanges> categoriesChanges, Microsoft.Office.Project.Server.Library.Security.SecurityPrincipalType principalType, string principalColumnName, bool requireMatchingRelationForPermission)
	{
		for (int num = permissionsTable.Rows.Count - 1; num >= 0; num--)
		{
			DataRow dataRow = permissionsTable.Rows[num];
			if (dataRow.RowState != DataRowState.Added && dataRow.RowState != DataRowState.Deleted)
			{
				permissionsTable.Rows.Remove(dataRow);
				continue;
			}
			DataRowVersion version = ((dataRow.RowState == DataRowState.Deleted) ? DataRowVersion.Original : DataRowVersion.Default);
			Guid key = (Guid)dataRow["WSEC_CAT_UID", version];
			Guid guid = (Guid)dataRow[principalColumnName, version];
			Guid item = (Guid)dataRow["WSEC_FEA_ACT_UID", version];
			SecurityCategoryChanges securityCategoryChanges = categoriesChanges[key];
			if (securityCategoryChanges.State == DataRowState.Added)
			{
				if (dataRow.RowState == DataRowState.Deleted)
				{
					_context.Error.AddRowErrorTag(1920494960u, ULSCat.msoulscat_PS_ProjectSecurity, dataRow, PSErrorID.SecurityCategoryCannotDeletePermissionForNewlyAddedCategory);
					continue;
				}
			}
			else if (securityCategoryChanges.State == DataRowState.Deleted)
			{
				if (dataRow.RowState == DataRowState.Added)
				{
					_context.Error.AddRowErrorTag(1920494961u, ULSCat.msoulscat_PS_ProjectSecurity, dataRow, PSErrorID.SecurityCategoryCannotAddPermissionForDeletedCategory);
					continue;
				}
				if (dataRow.RowState == DataRowState.Deleted)
				{
					permissionsTable.Rows.Remove(dataRow);
					continue;
				}
			}
			SecurityCategoryRelationChange securityCategoryRelationChange;
			if (securityCategoryChanges.RelationChanges.ContainsKey(guid))
			{
				securityCategoryRelationChange = securityCategoryChanges.RelationChanges[guid];
			}
			else
			{
				if (requireMatchingRelationForPermission)
				{
					_context.Error.AddRowErrorTag(1920495724u, ULSCat.msoulscat_PS_ProjectSecurity, dataRow, PSErrorID.SecurityCategoryPermissionMustHaveMatchingRelation);
					continue;
				}
				securityCategoryRelationChange = new SecurityCategoryRelationChange(principalType, guid, DataRowState.Unchanged);
				securityCategoryChanges.RelationChanges.Add(guid, securityCategoryRelationChange);
			}
			if (securityCategoryRelationChange.RowState == DataRowState.Added)
			{
				if (dataRow.RowState == DataRowState.Deleted)
				{
					_context.Error.AddRowErrorTag(1920495725u, ULSCat.msoulscat_PS_ProjectSecurity, dataRow, PSErrorID.SecurityCategoryCannotDeletePermissionForNewlyAddedRelation);
					continue;
				}
			}
			else if (securityCategoryRelationChange.RowState == DataRowState.Deleted)
			{
				if (dataRow.RowState == DataRowState.Added)
				{
					_context.Error.AddRowErrorTag(1920495985u, ULSCat.msoulscat_PS_ProjectSecurity, dataRow, PSErrorID.SecurityCategoryCannotAddPermissionForDeletedRelation);
					continue;
				}
				if (dataRow.RowState == DataRowState.Deleted)
				{
					permissionsTable.Rows.Remove(dataRow);
				}
			}
			securityCategoryRelationChange.ChangedPermissions.Add(item);
		}
	}

	public void ValidateTemplateDataSet(SecurityTemplatesDataSet template)
	{
		Dictionary<Guid, object> allCategoryPermGuids = AllCategoryPermGuids;
		Dictionary<Guid, object> allGlobalPermGuids = AllGlobalPermGuids;
		Dictionary<Guid, object> dict = new Dictionary<Guid, object>();
		dict = AppendGuidArrayToDictionary(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(template.SecurityTemplates, "WSEC_TMPL_UID"), dict);
		ValidateItems(template.GlobalPermissions, template.GlobalPermissions.WSEC_TMPL_UIDColumn, dict, PSErrorID.SecurityInvalidTemplateUidRef);
		ValidateItems(template.GlobalPermissions, template.GlobalPermissions.WSEC_FEA_ACT_UIDColumn, allGlobalPermGuids, PSErrorID.SecurityInvalidGlobalPermissionUidRef);
		ValidateItems(template.CategoryPermissions, template.CategoryPermissions.WSEC_TMPL_UIDColumn, dict, PSErrorID.SecurityInvalidTemplateUidRef);
		ValidateItems(template.CategoryPermissions, template.CategoryPermissions.WSEC_FEA_ACT_UIDColumn, allCategoryPermGuids, PSErrorID.SecurityInvalidCategoryPermissionUidRef);
	}

	public void ValidateGroupDataSet(SecurityGroupsDataSet groups)
	{
		Dictionary<Guid, object> allCategoryPermGuids = AllCategoryPermGuids;
		Dictionary<Guid, object> allGlobalPermGuids = AllGlobalPermGuids;
		Dictionary<Guid, object> allCategoryGuids = AllCategoryGuids;
		Dictionary<Guid, object> dict = new Dictionary<Guid, object>();
		Dictionary<Guid, object> allUserGuids = AllUserGuids;
		dict = AppendGuidArrayToDictionary(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(groups.SecurityGroups, groups.SecurityGroups.WSEC_GRP_UIDColumn.ColumnName), dict);
		ValidateItems(groups.CategoryPermissions, groups.CategoryPermissions.WSEC_GRP_UIDColumn, dict, PSErrorID.SecurityInvalidGroupUidRef);
		ValidateItems(groups.CategoryPermissions, groups.CategoryPermissions.WSEC_FEA_ACT_UIDColumn, allCategoryPermGuids, PSErrorID.SecurityInvalidCategoryPermissionUidRef);
		ValidateItems(groups.CategoryPermissions, groups.CategoryPermissions.WSEC_CAT_UIDColumn, allCategoryGuids, PSErrorID.SecurityInvalidCategoryUidRef);
		ValidateItems(groups.GlobalPermissions, groups.GlobalPermissions.WSEC_GRP_UIDColumn, dict, PSErrorID.SecurityInvalidGroupUidRef);
		ValidateItems(groups.GlobalPermissions, groups.GlobalPermissions.WSEC_FEA_ACT_UIDColumn, allGlobalPermGuids, PSErrorID.SecurityInvalidGlobalPermissionUidRef);
		ValidateItems(groups.GroupMembers, groups.GroupMembers.WSEC_GRP_UIDColumn, dict, PSErrorID.SecurityInvalidGroupUidRef);
		ValidateItems(groups.GroupMembers, groups.GroupMembers.RES_UIDColumn, allUserGuids, PSErrorID.SecurityInvalidUserUidRef);
		ValidateItems(groups.SecurityPrincipleCategoryRelations, groups.SecurityPrincipleCategoryRelations.WSEC_GRP_UIDColumn, dict, PSErrorID.SecurityInvalidGroupUidRef);
		ValidateItems(groups.SecurityPrincipleCategoryRelations, groups.SecurityPrincipleCategoryRelations.WSEC_CAT_UIDColumn, allCategoryGuids, PSErrorID.SecurityInvalidCategoryUidRef);
	}

	private void ValidateADGroupsAndSetADGroupNames(SecurityGroupsDataSet groups)
	{
		ActiveDirectoryUtility activeDirectoryUtility = new ActiveDirectoryUtility(_context);
		foreach (SecurityGroupsDataSet.SecurityGroupsRow row in groups.SecurityGroups.Rows)
		{
			row.WSEC_GRP_AD_GROUP = null;
			if (!row.IsWSEC_GRP_AD_GUIDNull() && row.WSEC_GRP_AD_GUID != Guid.Empty)
			{
				ActiveDirectoryGroup activeDirectoryGroup = activeDirectoryUtility.TryGetGroupInfoByGuid(row.WSEC_GRP_AD_GUID);
				switch (activeDirectoryUtility.ValidateADObjectIsWithinTenancy(activeDirectoryGroup))
				{
				case ActiveDirectoryUtility.AdObjectValidationResult.ActiveDirectoryFailedToResolve:
					_context.Error.AddRowErrorTag(1443847u, ULSCat.msoulscat_PS_Administration, row, "WSEC_GRP_AD_GUID", PSErrorID.GeneralInvalidColumnValue, string.Format(CultureInfo.InvariantCulture, "WSEC_GRP_AD_GUID.  AD failed to resolve '{0}' ({1})", new object[2] { row.WSEC_GRP_AD_GUID, row.WSEC_GRP_AD_GROUP }));
					break;
				case ActiveDirectoryUtility.AdObjectValidationResult.OutsideDistinguishedNameFilter:
					_context.Error.AddRowErrorTag(1623634u, ULSCat.msoulscat_PS_Administration, row, "WSEC_GRP_AD_GUID", PSErrorID.GeneralInvalidColumnValue, string.Format(CultureInfo.InvariantCulture, "WSEC_GRP_AD_GUID.  '{0}' ({1}) is outside of the distinguished name filter.", new object[2] { row.WSEC_GRP_AD_GUID, row.WSEC_GRP_AD_GROUP }));
					break;
				default:
					row.WSEC_GRP_AD_GROUP = activeDirectoryGroup.DisplayName;
					break;
				}
			}
		}
	}

	public void ValidateResourceAuthorizationDataSet(ResourceAuthorizationDataSet users)
	{
		Dictionary<Guid, object> allCategoryPermGuids = AllCategoryPermGuids;
		Dictionary<Guid, object> allGlobalPermGuids = AllGlobalPermGuids;
		Dictionary<Guid, object> allCategoryGuids = AllCategoryGuids;
		Dictionary<Guid, object> allGroupGuids = AllGroupGuids;
		Dictionary<Guid, object> allUserGuids = AllUserGuids;
		allUserGuids = AppendGuidArrayToDictionary(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(users.Resources, users.Resources.RES_UIDColumn.ColumnName), allUserGuids);
		ValidateItems(users.CategoryPermissions, users.CategoryPermissions.RES_UIDColumn, allUserGuids, PSErrorID.SecurityInvalidUserUidRef);
		ValidateItems(users.CategoryPermissions, users.CategoryPermissions.WSEC_FEA_ACT_UIDColumn, allCategoryPermGuids, PSErrorID.SecurityInvalidCategoryPermissionUidRef);
		ValidateItems(users.CategoryPermissions, users.CategoryPermissions.WSEC_CAT_UIDColumn, allCategoryGuids, PSErrorID.SecurityInvalidCategoryUidRef);
		ValidateItems(users.GlobalPermissions, users.GlobalPermissions.RES_UIDColumn, allUserGuids, PSErrorID.SecurityInvalidUserUidRef);
		ValidateItems(users.GlobalPermissions, users.GlobalPermissions.WSEC_FEA_ACT_UIDColumn, allGlobalPermGuids, PSErrorID.SecurityInvalidGlobalPermissionUidRef);
		ValidateItems(users.GroupMemberships, users.GroupMemberships.WSEC_GRP_UIDColumn, allGroupGuids, PSErrorID.SecurityInvalidGroupUidRef);
		ValidateItems(users.GroupMemberships, users.GroupMemberships.RES_UIDColumn, allUserGuids, PSErrorID.SecurityInvalidUserUidRef);
		ValidateItems(users.SecurityPrincipleCategoryRelations, users.SecurityPrincipleCategoryRelations.RES_UIDColumn, allUserGuids, PSErrorID.SecurityInvalidUserUidRef);
		ValidateItems(users.SecurityPrincipleCategoryRelations, users.SecurityPrincipleCategoryRelations.WSEC_CAT_UIDColumn, allCategoryGuids, PSErrorID.SecurityInvalidCategoryUidRef);
		foreach (ResourceAuthorizationDataSet.ResourcesRow item in from dr in users.Resources.OfType<ResourceAuthorizationDataSet.ResourcesRow>()
			where dr.RES_UID == Microsoft.Office.Project.Server.Library.Admin.ProjectServerSystemAccountResUid
			select dr)
		{
			_context.Error.AddRowErrorTag(264355u, ULSCat.msoulscat_PS_Administration, item, PSErrorID.ResourceUIDInvalid);
		}
	}

	public void CreateGroups(SecurityGroupsDataSet groups)
	{
		_context.Error.SendTraceTag(947153261u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, $"CreateGroups. User ID = {_context.ResId}");
		if (PerformPsiSecurityModeCheck())
		{
			CreateGroupsInternal(groups);
		}
	}

	internal void CreateGroupsInternal(SecurityGroupsDataSet groups)
	{
		if (groups == null || groups.SecurityGroups == null)
		{
			_context.Error.AddGeneralErrorTag(909339187u, ULSCat.msoulscat_PS_Administration, "groups", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		TrimGroupNames(groups);
		if (!ValidateAndNormalizeSecurityGroupUpdate(groups, isCreation: true))
		{
			return;
		}
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		SecurityEventManager.StorePostMethodsToFire storePostMethodsToFire = new SecurityEventManager.StorePostMethodsToFire(_context, serverEventManager.Security);
		foreach (SecurityGroupsDataSet.SecurityGroupsRow row in groups.SecurityGroups.Rows)
		{
			row.AcceptChanges();
			row.SetAdded();
			_context.Error.SendTraceTag(947153262u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, $"CreateGroups. Group ID = {row.WSEC_GRP_UID}. Group Name = {PIIUtility.FormatForPIIScrub(row.WSEC_GRP_NAME)}");
		}
		GroupCreatePreEventArgs e = new GroupCreatePreEventArgs(groups);
		e = serverEventManager.Security.FireGroupCreating(_context, e);
		if (_context.Error.HasErrors)
		{
			return;
		}
		storePostMethodsToFire.AddPostMethod(SecurityEventManager.SecurityPostEventMethods.FireGroupCreated, new GroupCreatePostEventArgs(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(groups.SecurityGroups, "WSEC_GRP_UID")));
		PSPermissionSynchronizer permissionSynchronizerForGroup = GetPermissionSynchronizerForGroup(groups);
		_context.Dal.BeginTransaction();
		try
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)238, (ProjectEntity)20);
			foreach (SecurityGroupsDataSet.SecurityGroupsRow row2 in groups.SecurityGroups.Rows)
			{
				Guid wSEC_GRP_UID = row2.WSEC_GRP_UID;
				if (wSEC_GRP_UID == Guid.Empty)
				{
					_context.Error.AddRowErrorTag(909339188u, ULSCat.msoulscat_PS_Administration, row2, PSErrorID.GeneralInvalidColumnValue, row2.Table.Columns["WSEC_GRP_UID"]);
				}
				int num = _context.Dal.Operational.Admin.CreateGroup(row2.WSEC_GRP_UID, row2.WSEC_GRP_NAME, row2.IsWSEC_GRP_DESCNull() ? "" : row2.WSEC_GRP_DESC, row2.IsWSEC_GRP_AD_GROUPNull() ? "" : row2.WSEC_GRP_AD_GROUP, row2.IsWSEC_GRP_AD_GUIDNull() ? ((Guid?)null) : new Guid?(row2.WSEC_GRP_AD_GUID));
				if (num != 2)
				{
					_context.Error.AddRowErrorTag(909339189u, ULSCat.msoulscat_PS_Administration, row2, PSErrorID.SecurityGroupCouldNotBeCreated);
					return;
				}
			}
			SetGroupDetails(groups);
			_context.Dal.CommitTransaction();
			storePostMethodsToFire.FireAllStoredPostMethods();
		}
		catch
		{
			_context.Dal.RollbackTransaction();
			throw;
		}
		permissionSynchronizerForGroup.QueueSynchronizeUsers();
	}

	public SecurityGroupsDataSet ReadGroupMembers(Guid groupUid)
	{
		SecurityGroupsDataSet result = null;
		if (PerformPsiSecurityModeCheck())
		{
			result = _context.Dal.Operational.Admin.ReadGroupMembers(groupUid);
		}
		return result;
	}

	public SecurityGroupsDataSet ReadGroup(Guid groupUid)
	{
		if (!PerformPsiSecurityModeCheck())
		{
			return null;
		}
		return ReadGroupInternal(groupUid);
	}

	internal SecurityGroupsDataSet ReadGroupInternal(Guid groupUid)
	{
		SecurityGroupsDataSet securityGroupsDataSet = _context.Dal.Operational.Admin.ReadGroup(groupUid);
		if (securityGroupsDataSet.SecurityGroups.Rows.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(909339190u, ULSCat.msoulscat_PS_Administration, "Group does not exist.", PSErrorID.GeneralInvalidObject, "SecurityGroupsDataSet");
			return null;
		}
		PrjAdminResourceManager.LocalizeColumns(securityGroupsDataSet.SecurityGroups, _context, "WSEC_GRP_NAME", "WSEC_GRP_DESC");
		return securityGroupsDataSet;
	}

	public SecurityGroupsDataSet ReadGroupSummariesAll()
	{
		SecurityGroupsDataSet securityGroupsDataSet = _context.Dal.Operational.Admin.ReadGroupSummariesAll();
		PrjAdminResourceManager.LocalizeColumns(securityGroupsDataSet.SecurityGroups, _context, "WSEC_GRP_NAME", "WSEC_GRP_DESC");
		return securityGroupsDataSet;
	}

	public SecurityGroupsDataSet ReadGroupSummary(Guid groupUid)
	{
		SecurityGroupsDataSet securityGroupsDataSet = _context.Dal.Operational.Admin.ReadGroupSummary(groupUid);
		PrjAdminResourceManager.LocalizeColumns(securityGroupsDataSet.SecurityGroups, _context, "WSEC_GRP_NAME", "WSEC_GRP_DESC");
		return securityGroupsDataSet;
	}

	public SecurityGroupsDataSet ReadGroupList()
	{
		if (!PerformPsiSecurityModeCheck())
		{
			return null;
		}
		return ReadGroupListInternal();
	}

	internal SecurityGroupsDataSet ReadGroupListInternal()
	{
		SecurityGroupsDataSet securityGroupsDataSet = _context.Dal.Operational.Admin.ReadGroupList();
		PrjAdminResourceManager.LocalizeColumns(securityGroupsDataSet.SecurityGroups, _context, "WSEC_GRP_NAME");
		return securityGroupsDataSet;
	}

	public SecurityGroupsDataSet ReadGroupListUsingCategoryPermissionCheck(Guid[] projUids)
	{
		if (!CheckSecurableObjectsAccess(projUids, GetAllProjectsResCanAccess(PSSecurityCategoryPermission.ManageBasicProjectSecurity, null), _context.Error))
		{
			return null;
		}
		SecurityGroupsDataSet securityGroupsDataSet = _context.Dal.Operational.Admin.ReadGroupList();
		PrjAdminResourceManager.LocalizeColumns(securityGroupsDataSet.SecurityGroups, _context, "WSEC_GRP_NAME");
		return securityGroupsDataSet;
	}

	public void DeleteGroups(Guid[] groupUids)
	{
		_context.Error.SendTraceTag(947153263u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, $"DeleteGroups. User ID = {_context.ResId}");
		if (PerformPsiSecurityModeCheck())
		{
			DeleteGroupsInternal(groupUids);
		}
	}

	internal void DeleteGroupsInternal(Guid[] groupUids)
	{
		SecurityGroupsDataSet securityGroupsDataSet = ReadGroupList();
		ValidateNotDefaultGroups(groupUids);
		ValidateGroupsExist(groupUids, securityGroupsDataSet);
		CreateGuidTable(groupUids);
		if (!_context.Error.HasErrors)
		{
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
			SecurityEventManager.StorePostMethodsToFire storePostMethodsToFire = new SecurityEventManager.StorePostMethodsToFire(_context, serverEventManager.Security);
			SecurityGroupsDataSet securityGroupsDataSet2 = new SecurityGroupsDataSet();
			foreach (Guid wSEC_GRP_UID in groupUids)
			{
				SecurityGroupsDataSet.SecurityGroupsRow securityGroupsRow = securityGroupsDataSet.SecurityGroups.FindByWSEC_GRP_UID(wSEC_GRP_UID);
				securityGroupsDataSet2.SecurityGroups.ImportRow(securityGroupsRow);
				_context.Error.SendTraceTag(947153264u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, $"DeleteGroups. Group ID = {securityGroupsRow.WSEC_GRP_UID}. Group Name = {PIIUtility.FormatForPIIScrub(securityGroupsRow.WSEC_GRP_NAME)}");
			}
			serverEventManager.Security.FireGroupDeleting(_context, new GroupDeletePreEventArgs(groupUids, string.Empty));
			if (!_context.Error.HasErrors)
			{
				storePostMethodsToFire.AddPostMethod(SecurityEventManager.SecurityPostEventMethods.FireGroupDeleted, new GroupDeletePostEventArgs(groupUids, string.Empty));
				PSPermissionSynchronizer permissionSynchronizerForGroup = GetPermissionSynchronizerForGroup(securityGroupsDataSet2);
				AuditLogger.LogAudit(_context, (SharePointAuditOperation)238, (ProjectEntity)20);
				_context.Dal.Operational.Admin.DeleteGroups(groupUids);
				permissionSynchronizerForGroup.QueueSynchronizeUsers();
				storePostMethodsToFire.FireAllStoredPostMethods();
			}
		}
	}

	private void ValidateNotDefaultGroups(Guid[] groupUids)
	{
		if (groupUids == null)
		{
			_context.Error.AddGeneralErrorTag(909339191u, ULSCat.msoulscat_PS_Administration, "groupUids", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		foreach (Guid guid in groupUids)
		{
			if (PSSecurityGroup.IsDefault(guid))
			{
				_context.Error.AddArrayItemErrorTag(909339192u, ULSCat.msoulscat_PS_Administration, guid, "groupUids", PSErrorID.SecurityCannotDeleteDefaultGroup);
			}
		}
	}

	public void CreateCategories(SecurityCategoriesDataSet categories)
	{
		_context.Error.SendTraceTag(947153265u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, $"CreateCategories. User ID = {_context.ResId}");
		if (PerformPsiSecurityModeCheck())
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)237, (ProjectEntity)19);
			CreateCategoriesInternal(categories);
		}
	}

	internal void CreateCategoriesInternal(SecurityCategoriesDataSet categories)
	{
		try
		{
			_context.Error.SendTraceTag(2495046u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "Entering CreateCategoriesInternal");
			if (categories == null)
			{
				_context.Error.AddGeneralErrorTag(909339241u, ULSCat.msoulscat_PS_Administration, "categories", PSErrorID.GeneralParameterCannotBeNull);
				return;
			}
			TrimCategoryNames(categories);
			if (!ValidateSecurityCategoryUpdate(categories, isCreation: true))
			{
				_context.Error.SendTraceTag(2495047u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Failed parameter validation");
				return;
			}
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
			SecurityEventManager.StorePostMethodsToFire storePostMethodsToFire = new SecurityEventManager.StorePostMethodsToFire(_context, serverEventManager.Security);
			foreach (SecurityCategoriesDataSet.SecurityCategoriesRow row in categories.SecurityCategories.Rows)
			{
				row.AcceptChanges();
				row.SetAdded();
				_context.Error.SendTraceTag(947153266u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, $"CreateCategories. Category ID = {row.WSEC_CAT_UID}. Category Name = {row.WSEC_CAT_NAME}");
			}
			serverEventManager.Security.FireCategoryCreating(_context, new CategoryCreatePreEventArgs(categories));
			if (_context.Error.HasErrors)
			{
				return;
			}
			storePostMethodsToFire.AddPostMethod(SecurityEventManager.SecurityPostEventMethods.FireCategoryCreated, new CategoryCreatePostEventArgs(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(categories.SecurityCategories, "WSEC_CAT_UID")));
			PSPermissionSynchronizer permissionSynchronizerForCategory = GetPermissionSynchronizerForCategory(categories);
			_context.Dal.BeginTransaction();
			try
			{
				foreach (SecurityCategoriesDataSet.SecurityCategoriesRow securityCategory in categories.SecurityCategories)
				{
					Guid wSEC_CAT_UID = securityCategory.WSEC_CAT_UID;
					if (wSEC_CAT_UID == Guid.Empty)
					{
						_context.Error.AddRowErrorTag(909339242u, ULSCat.msoulscat_PS_Administration, securityCategory, PSErrorID.GeneralInvalidColumnValue, securityCategory.Table.Columns["WSEC_CAT_UID"]);
					}
					int num = _context.Dal.Operational.Admin.CreateCategory(securityCategory.WSEC_CAT_UID, securityCategory.WSEC_CAT_NAME, securityCategory.IsWSEC_CAT_DESCNull() ? "" : securityCategory.WSEC_CAT_DESC);
					if (num != 1)
					{
						_context.Error.AddRowErrorTag(909339243u, ULSCat.msoulscat_PS_Administration, securityCategory, PSErrorID.SecurityCategoryCouldNotBeCreated);
						_context.Dal.RollbackTransaction();
						return;
					}
				}
				SetCategoryDetails(categories);
				_context.Dal.CommitTransaction();
			}
			catch
			{
				_context.Dal.RollbackTransaction();
				throw;
			}
			permissionSynchronizerForCategory.QueueSynchronizeUsers();
			storePostMethodsToFire.FireAllStoredPostMethods();
		}
		finally
		{
			_context.Error.SendTraceTag(2495048u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "Leaving CreateCategoriesInternal");
		}
	}

	public bool AnyRowsCreatedOrDeleted(DataTable tbl)
	{
		bool result = false;
		foreach (DataRow row in tbl.Rows)
		{
			if (row.RowState == DataRowState.Deleted)
			{
				_context.Error.AddRowErrorTag(947350839u, ULSCat.msoulscat_PS_Administration, row, PSErrorID.SecurityDeleteNotSupportedBySetMethod);
				result = true;
			}
		}
		return result;
	}

	public void SetCategories(SecurityCategoriesDataSet categories)
	{
		_context.Error.SendTraceTag(947153267u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, $"SetCategories. User ID = {_context.ResId}");
		if (PerformPsiSecurityModeCheck())
		{
			SetCategoriesInternal(categories);
		}
	}

	internal void SetCategoriesInternal(SecurityCategoriesDataSet categories)
	{
		if (categories == null)
		{
			_context.Error.AddGeneralErrorTag(909339244u, ULSCat.msoulscat_PS_Administration, "categories", PSErrorID.GeneralParameterCannotBeNull);
		}
		else
		{
			if (AnyRowsCreatedOrDeleted(categories.SecurityCategories))
			{
				return;
			}
			TrimCategoryNames(categories);
			if (!ValidateSecurityCategoryUpdate(categories, isCreation: false))
			{
				return;
			}
			SecurityCategoriesDataSet securityCategoriesDataSet = _context.Dal.Operational.Admin.ReadCategorySummariesAll();
			PrjAdminResourceManager.TrimChanges(categories.SecurityCategories, securityCategoriesDataSet.SecurityCategories, _context, "WSEC_CAT_NAME", "WSEC_CAT_DESC");
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
			SecurityEventManager.StorePostMethodsToFire storePostMethodsToFire = new SecurityEventManager.StorePostMethodsToFire(_context, serverEventManager.Security);
			categories.AcceptChanges();
			foreach (SecurityCategoriesDataSet.SecurityCategoriesRow row in categories.SecurityCategories.Rows)
			{
				row.SetModified();
				_context.Error.SendTraceTag(947153268u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, $"SetCategories. Category ID = {row.WSEC_CAT_UID}. Category Name = {row.WSEC_CAT_NAME}");
			}
			serverEventManager.Security.FireCategoryUpdating(_context, new CategorySetPreEventArgs(categories));
			if (!_context.Error.HasErrors)
			{
				storePostMethodsToFire.AddPostMethod(SecurityEventManager.SecurityPostEventMethods.FireCategoryUpdated, new CategorySetPostEventArgs(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(categories.SecurityCategories, "WSEC_CAT_UID")));
				PSPermissionSynchronizer permissionSynchronizerForCategory = GetPermissionSynchronizerForCategory(categories);
				_context.Dal.BeginTransaction();
				try
				{
					AuditLogger.LogAudit(_context, (SharePointAuditOperation)237, (ProjectEntity)19);
					_context.Dal.Operational.Admin.SetCategories(categories);
					SetCategoryDetails(categories);
					_context.Dal.CommitTransaction();
				}
				catch
				{
					_context.Dal.RollbackTransaction();
					throw;
				}
				permissionSynchronizerForCategory.QueueSynchronizeUsers();
				storePostMethodsToFire.FireAllStoredPostMethods();
			}
		}
	}

	private bool ValidateSecurityCategoryUpdate(SecurityCategoriesDataSet categories, bool isCreation)
	{
		Validation validation = new Validation(_context, AdminDal._SecurityCategoriesTableInfo, categories.SecurityCategories);
		if (isCreation)
		{
			Validation.CheckDataRowStatesForCreate(categories, _context);
			ValidateCategoryUidsUnique(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(categories.SecurityCategories, "WSEC_CAT_UID", includeFromAddedRows: true, includeFromModifiedRows: true, includeFromDeletedRows: false, includeFromUnchangedRows: true));
		}
		validation.ValidateChanges();
		ValidateCategoryRules(categories);
		ValidateCategoryDataSet(categories);
		return !_context.Error.HasErrors;
	}

	private void SetCategoryDetails(SecurityCategoriesDataSet category)
	{
		AdminDal admin = _context.Dal.Operational.Admin;
		foreach (SecurityCategoriesDataSet.SecurityCategoriesRow row in category.SecurityCategories.Rows)
		{
			Guid wSEC_CAT_UID = row.WSEC_CAT_UID;
			admin.DeleteCategoryPermissionsAll(wSEC_CAT_UID);
			admin.DeleteCategoryRelationsAll(wSEC_CAT_UID);
			admin.DeleteCategoryObjectsAll(wSEC_CAT_UID);
			admin.DeleteCategoryRulesAll(wSEC_CAT_UID);
			Guid[] relations = PSDBUtility.ExtractArrayOfSpecificKeysFromDataRows(category.GroupRelations.Select("WSEC_CAT_UID='" + wSEC_CAT_UID.ToString(string.Empty, CultureInfo.InvariantCulture) + "'"), "WSEC_GRP_UID");
			admin.CreateCategoryGroupRelations(relations, wSEC_CAT_UID);
			Guid[] relations2 = PSDBUtility.ExtractArrayOfSpecificKeysFromDataRows(category.UserRelations.Select("WSEC_CAT_UID='" + wSEC_CAT_UID.ToString(string.Empty, CultureInfo.InvariantCulture) + "'"), "RES_UID");
			admin.CreateCategoryUserRelations(relations2, wSEC_CAT_UID);
		}
		admin.CreateCategoryGroupPermissions(category.GroupPermissions);
		admin.CreateCategoryUserPermissions(category.UserPermissions);
		admin.CreateCategoryObjects(category.SecurityCategoryObjects);
		admin.CreateCategoryRules(category.SecurityCategoryRules);
	}

	public SecurityCategoriesDataSet ReadCategory(Guid categoryUid)
	{
		if (!PerformPsiSecurityModeCheck())
		{
			return null;
		}
		return ReadCategoryInternal(categoryUid);
	}

	internal SecurityCategoriesDataSet ReadCategoryInternal(Guid categoryUid)
	{
		SecurityCategoriesDataSet securityCategoriesDataSet = _context.Dal.Operational.Admin.ReadCategory(categoryUid);
		if (securityCategoriesDataSet.SecurityCategories.Rows.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(909339245u, ULSCat.msoulscat_PS_Administration, "Category does not exist.", PSErrorID.GeneralInvalidObject, "SecurityCategoriesDataSet");
			return null;
		}
		PrjAdminResourceManager.LocalizeColumns(securityCategoriesDataSet.SecurityCategories, _context, "WSEC_CAT_NAME", "WSEC_CAT_DESC");
		return securityCategoriesDataSet;
	}

	public SecurityCategoriesDataSet ReadCategorySummariesAll()
	{
		SecurityCategoriesDataSet securityCategoriesDataSet = _context.Dal.Operational.Admin.ReadCategorySummariesAll();
		PrjAdminResourceManager.LocalizeColumns(securityCategoriesDataSet.SecurityCategories, _context, "WSEC_CAT_NAME", "WSEC_CAT_DESC");
		return securityCategoriesDataSet;
	}

	public SecurityCategoriesDataSet ReadCategoryList()
	{
		if (!PerformPsiSecurityModeCheck())
		{
			return null;
		}
		return ReadCategoryListInternal();
	}

	internal SecurityCategoriesDataSet ReadCategoryListInternal()
	{
		SecurityCategoriesDataSet securityCategoriesDataSet = _context.Dal.Operational.Admin.ReadCategoryList();
		PrjAdminResourceManager.LocalizeColumns(securityCategoriesDataSet.SecurityCategories, _context, "WSEC_CAT_NAME");
		return securityCategoriesDataSet;
	}

	public void CreateProjectCategories(SecurityProjectCategoriesDataSet categories)
	{
		_context.Error.SendTraceTag(1920495987u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, $"CreateProjectCategories. User ID = {_context.ResId}");
		if (PerformPsiSecurityModeCheck())
		{
			CreateProjectCategoriesInternal(categories);
		}
	}

	internal void CreateProjectCategoriesInternal(SecurityProjectCategoriesDataSet categories)
	{
		if (categories == null)
		{
			_context.Error.AddGeneralErrorTag(1920495988u, ULSCat.msoulscat_PS_ProjectSecurity, "categories", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		PSDBUtility.CleanupDataTable(categories.UserPermissions, new DataRowState[3]
		{
			DataRowState.Added,
			DataRowState.Deleted,
			DataRowState.Modified
		});
		PSDBUtility.CleanupDataTable(categories.GroupPermissions, new DataRowState[3]
		{
			DataRowState.Added,
			DataRowState.Deleted,
			DataRowState.Modified
		});
		PSDBUtility.CleanupDataTable(categories.UserRelations, new DataRowState[3]
		{
			DataRowState.Added,
			DataRowState.Deleted,
			DataRowState.Modified
		});
		PSDBUtility.CleanupDataTable(categories.GroupRelations, new DataRowState[3]
		{
			DataRowState.Added,
			DataRowState.Deleted,
			DataRowState.Modified
		});
		PSDBUtility.CleanupDataTable(categories.ProjectCategories, new DataRowState[3]
		{
			DataRowState.Added,
			DataRowState.Deleted,
			DataRowState.Modified
		});
		ValidateProjectCategoryDataSetForInsertOnly(categories, out var categoriesChanges);
		if (_context.Error.HasErrors || !CheckSecurableObjectsAccess(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(categories.ProjectCategories, "PROJ_UID"), GetAllProjectsResCanAccess(PSSecurityCategoryPermission.ManageBasicProjectSecurity, null), _context.Error))
		{
			return;
		}
		foreach (SecurityProjectCategoriesDataSet.ProjectCategoriesRow row in categories.ProjectCategories.Rows)
		{
			_context.Error.SendTraceTag(1920495989u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, $"CreateProjectCategories. Category ID = {row.WSEC_CAT_UID}. Project ID = {row.PROJ_UID}");
		}
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		SecurityEventManager.StorePostMethodsToFire storePostMethodsToFire = new SecurityEventManager.StorePostMethodsToFire(_context, serverEventManager.Security);
		serverEventManager.Security.FireProjectCategoryCreating(_context, new ProjectCategoryCreatePreEventArgs(categories));
		if (_context.Error.HasErrors)
		{
			return;
		}
		storePostMethodsToFire.AddPostMethod(SecurityEventManager.SecurityPostEventMethods.FireProjectCategoryCreated, new ProjectCategoryCreatePostEventArgs(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(categories.ProjectCategories, "WSEC_CAT_UID")));
		PSPermissionSynchronizer permissionSynchronizerForProjectCategory = GetPermissionSynchronizerForProjectCategory(categories);
		_context.Dal.BeginTransaction();
		try
		{
			UpdateProjectCategoriesDetails(categories, categoriesChanges);
			if (_context.Error.HasErrors)
			{
				_context.Dal.RollbackTransaction();
				return;
			}
			_context.Dal.CommitTransaction();
		}
		catch
		{
			_context.Dal.RollbackTransaction();
			throw;
		}
		permissionSynchronizerForProjectCategory.QueueSynchronizeUsers();
		storePostMethodsToFire.FireAllStoredPostMethods();
	}

	public void UpdateProjectCategories(SecurityProjectCategoriesDataSet categories)
	{
		_context.Error.SendTraceTag(1920495990u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, $"UpdateProjectCategories. User ID = {_context.ResId}");
		if (PerformPsiSecurityModeCheck())
		{
			UpdateProjectCategoriesInternal(categories);
		}
	}

	internal void UpdateProjectCategoriesInternal(SecurityProjectCategoriesDataSet categories)
	{
		if (categories == null)
		{
			_context.Error.AddGeneralErrorTag(1920495992u, ULSCat.msoulscat_PS_ProjectSecurity, "categories", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		PSDBUtility.CleanupDataTable(categories.UserPermissions, new DataRowState[3]
		{
			DataRowState.Added,
			DataRowState.Deleted,
			DataRowState.Modified
		});
		PSDBUtility.CleanupDataTable(categories.GroupPermissions, new DataRowState[3]
		{
			DataRowState.Added,
			DataRowState.Deleted,
			DataRowState.Modified
		});
		PSDBUtility.CleanupDataTable(categories.UserRelations, new DataRowState[3]
		{
			DataRowState.Added,
			DataRowState.Deleted,
			DataRowState.Modified
		});
		PSDBUtility.CleanupDataTable(categories.GroupRelations, new DataRowState[3]
		{
			DataRowState.Added,
			DataRowState.Deleted,
			DataRowState.Modified
		});
		PSDBUtility.CleanupDataTable(categories.ProjectCategories, new DataRowState[4]
		{
			DataRowState.Added,
			DataRowState.Deleted,
			DataRowState.Modified,
			DataRowState.Unchanged
		});
		ValidateProjectCategoryDataSetForInsertUpdateDelete(categories, out var categoriesChanges);
		if (_context.Error.HasErrors || !CheckSecurableObjectsAccess(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(categories.ProjectCategories, "PROJ_UID"), GetAllProjectsResCanAccess(PSSecurityCategoryPermission.ManageBasicProjectSecurity, null), _context.Error))
		{
			return;
		}
		for (int num = categories.ProjectCategories.Count - 1; num >= 0; num--)
		{
			if (!categoriesChanges.ContainsKey(categories.ProjectCategories[num].WSEC_CAT_UID))
			{
				categories.ProjectCategories.Rows.Remove(categories.ProjectCategories[num]);
			}
		}
		if (categories.ProjectCategories.Count < 1)
		{
			return;
		}
		foreach (SecurityProjectCategoriesDataSet.ProjectCategoriesRow row in categories.ProjectCategories.Rows)
		{
			_context.Error.SendTraceTag(1920495993u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, $"UpdateProjectCategories. Category ID = {row.WSEC_CAT_UID}.");
		}
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		SecurityEventManager.StorePostMethodsToFire storePostMethodsToFire = new SecurityEventManager.StorePostMethodsToFire(_context, serverEventManager.Security);
		serverEventManager.Security.FireProjectCategoryUpdating(_context, new ProjectCategorySetPreEventArgs(categories));
		if (_context.Error.HasErrors)
		{
			return;
		}
		storePostMethodsToFire.AddPostMethod(SecurityEventManager.SecurityPostEventMethods.FireProjectCategoryUpdated, new ProjectCategorySetPostEventArgs(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(categories.ProjectCategories, "WSEC_CAT_UID")));
		PSPermissionSynchronizer permissionSynchronizerForProjectCategory = GetPermissionSynchronizerForProjectCategory(categories);
		_context.Dal.BeginTransaction();
		try
		{
			UpdateProjectCategoriesDetails(categories, categoriesChanges);
			if (_context.Error.HasErrors)
			{
				_context.Dal.RollbackTransaction();
				return;
			}
			_context.Dal.CommitTransaction();
		}
		catch
		{
			_context.Dal.RollbackTransaction();
			throw;
		}
		permissionSynchronizerForProjectCategory.QueueSynchronizeUsers();
		storePostMethodsToFire.FireAllStoredPostMethods();
	}

	public void DeleteProjectCategories(Guid[] projUids)
	{
		if (PerformPsiSecurityModeCheck())
		{
			DeleteProjectCategoriesInternal(projUids);
		}
	}

	internal void DeleteProjectCategoriesInternal(Guid[] projUids)
	{
		if (projUids != null && projUids.Length >= 1 && CheckSecurableObjectsAccess(projUids, GetAllProjectsResCanAccess(PSSecurityCategoryPermission.ManageBasicProjectSecurity, null), _context.Error))
		{
			foreach (Guid projUid in projUids)
			{
				DeleteProjectCategoryInternal(projUid, verifyExistence: true, firePreEvent: true);
			}
		}
	}

	public void DeleteProjectCategory(Guid projUid, bool verifyExistence, bool firePreEvent)
	{
		DeleteProjectCategoryInternal(projUid, verifyExistence, firePreEvent);
	}

	private void DeleteProjectCategoryInternal(Guid projUid, bool verifyExistence, bool firePreEvent)
	{
		_context.Error.SendTraceTag(1920496236u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, $"DeleteProjectCategory. User ID = {_context.ResId}; Proj Uid = '{projUid}'.");
		Guid empty = Guid.Empty;
		SecurityProjectCategoriesDataSet securityProjectCategoriesDataSet = ReadProjectCategory(projUid);
		if (securityProjectCategoriesDataSet != null && securityProjectCategoriesDataSet.ProjectCategories.Count >= 1)
		{
			empty = (Guid)securityProjectCategoriesDataSet.ProjectCategories.Rows[0]["WSEC_CAT_UID"];
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
			SecurityEventManager.StorePostMethodsToFire storePostMethodsToFire = new SecurityEventManager.StorePostMethodsToFire(_context, serverEventManager.Security);
			if (firePreEvent)
			{
				serverEventManager.Security.FireProjectCategoryDeleting(_context, new ProjectCategoryDeletePreEventArgs(new Guid[1] { empty }, string.Empty));
				if (_context.Error.HasErrors)
				{
					return;
				}
			}
			storePostMethodsToFire.AddPostMethod(SecurityEventManager.SecurityPostEventMethods.FireProjectCategoryDeleted, new ProjectCategoryDeletePostEventArgs(new Guid[1] { empty }, string.Empty));
			foreach (SecurityProjectCategoriesDataSet.GroupPermissionsRow groupPermission in securityProjectCategoriesDataSet.GroupPermissions)
			{
				groupPermission.SetModified();
			}
			foreach (SecurityProjectCategoriesDataSet.UserPermissionsRow userPermission in securityProjectCategoriesDataSet.UserPermissions)
			{
				userPermission.SetModified();
			}
			PSPermissionSynchronizer permissionSynchronizerForProjectCategory = GetPermissionSynchronizerForProjectCategory(securityProjectCategoriesDataSet);
			_context.Dal.Operational.Admin.DeleteProjectCategory(empty);
			permissionSynchronizerForProjectCategory.QueueSynchronizeUsers();
			storePostMethodsToFire.FireAllStoredPostMethods();
		}
		else if (verifyExistence)
		{
			_context.Error.AddGeneralErrorTag(1920496242u, ULSCat.msoulscat_PS_Administration, $"Project Category for project '{projUid}' does not exist.", PSErrorID.GeneralInvalidObject, "SecurityProjectCategoriesDataSet");
		}
	}

	public SecurityProjectCategoriesDataSet ReadProjectCategory(Guid projUid)
	{
		if (!PerformPsiSecurityModeCheck())
		{
			return null;
		}
		return ReadProjectCategoryInternal(projUid);
	}

	internal SecurityProjectCategoriesDataSet ReadProjectCategoryInternal(Guid projUid)
	{
		if (!CheckSecurableObjectsAccess(new Guid[1] { projUid }, GetAllProjectsResCanAccess(PSSecurityCategoryPermission.ManageBasicProjectSecurity, null), _context.Error))
		{
			return null;
		}
		return _context.Dal.Operational.Admin.ReadProjectCategoryByProjUid(projUid);
	}

	private void UpdateProjectCategoriesDetails(SecurityProjectCategoriesDataSet categories, Dictionary<Guid, SecurityCategoryChanges> categoriesChanges)
	{
		try
		{
			AdminDal admin = _context.Dal.Operational.Admin;
			List<Guid> list = new List<Guid>();
			foreach (SecurityProjectCategoriesDataSet.ProjectCategoriesRow projectCategory in categories.ProjectCategories)
			{
				if (projectCategory.RowState == DataRowState.Added)
				{
					int num = admin.CreateProjectCategory(projectCategory.WSEC_CAT_UID, projectCategory.PROJ_UID);
					if (num != 1)
					{
						_context.Error.AddRowErrorTag(1920496484u, ULSCat.msoulscat_PS_Administration, projectCategory, PSErrorID.SecurityCategoryCouldNotBeCreated);
						return;
					}
				}
				else if (projectCategory.RowState == DataRowState.Deleted)
				{
					list.Add(projectCategory.PROJ_UID);
				}
			}
			foreach (Guid item in list)
			{
				DeleteProjectCategoryInternal(item, verifyExistence: true, firePreEvent: true);
			}
			if (_context.Error.HasErrors)
			{
				return;
			}
			foreach (KeyValuePair<Guid, SecurityCategoryChanges> categoriesChange in categoriesChanges)
			{
				Guid key = categoriesChange.Key;
				SecurityCategoryChanges value = categoriesChange.Value;
				if (value.State == DataRowState.Deleted)
				{
					continue;
				}
				List<Guid> list2 = new List<Guid>();
				List<Guid> list3 = new List<Guid>();
				List<Guid> list4 = new List<Guid>();
				List<Guid> list5 = new List<Guid>();
				List<Guid> list6 = new List<Guid>();
				List<Guid> list7 = new List<Guid>();
				foreach (SecurityCategoryRelationChange value2 in value.RelationChanges.Values)
				{
					if (value2.RowState == DataRowState.Added)
					{
						if (value2.PrincipalType == Microsoft.Office.Project.Server.Library.Security.SecurityPrincipalType.User)
						{
							list2.Add(value2.PrincipalUid);
						}
						else if (value2.PrincipalType == Microsoft.Office.Project.Server.Library.Security.SecurityPrincipalType.Group)
						{
							list3.Add(value2.PrincipalUid);
						}
					}
					else if (value2.RowState == DataRowState.Deleted)
					{
						if (value2.PrincipalType == Microsoft.Office.Project.Server.Library.Security.SecurityPrincipalType.User)
						{
							list4.Add(value2.PrincipalUid);
						}
						else if (value2.PrincipalType == Microsoft.Office.Project.Server.Library.Security.SecurityPrincipalType.Group)
						{
							list5.Add(value2.PrincipalUid);
						}
					}
					if (value2.RowState != DataRowState.Deleted)
					{
						if (value2.PrincipalType == Microsoft.Office.Project.Server.Library.Security.SecurityPrincipalType.User)
						{
							list6.Add(value2.PrincipalUid);
						}
						else if (value2.PrincipalType == Microsoft.Office.Project.Server.Library.Security.SecurityPrincipalType.Group)
						{
							list7.Add(value2.PrincipalUid);
						}
					}
				}
				DataSet dataSet = null;
				DataSet dataSet2 = null;
				if (list4.Count > 0)
				{
					dataSet = admin.DeleteCategoryUserRelations(PSDBUtility.GuidListToCommaDelimitedString(list4), key);
				}
				if (list5.Count > 0)
				{
					dataSet2 = admin.DeleteCategoryGroupRelations(PSDBUtility.GuidListToCommaDelimitedString(list5), key);
				}
				if (dataSet != null)
				{
					foreach (DataRow row in dataSet.Tables[0].Rows)
					{
						Guid key2 = (Guid)row["PRINCIPAL_UID"];
						SecurityCategoryRelationChange securityCategoryRelationChange = value.RelationChanges[key2];
						securityCategoryRelationChange.DeletedPermissions.Add((Guid)row["WSEC_FEA_ACT_UID"]);
					}
				}
				if (dataSet2 != null)
				{
					foreach (DataRow row2 in dataSet2.Tables[0].Rows)
					{
						Guid key2 = (Guid)row2["PRINCIPAL_UID"];
						SecurityCategoryRelationChange securityCategoryRelationChange = value.RelationChanges[key2];
						securityCategoryRelationChange.DeletedPermissions.Add((Guid)row2["WSEC_FEA_ACT_UID"]);
					}
				}
				if (list2.Count > 0)
				{
					admin.CreateCategoryUserRelations(list2, key);
				}
				if (list3.Count > 0)
				{
					admin.CreateCategoryGroupRelations(list3, key);
				}
			}
			PSErrorID pSErrorID = PSErrorID.NoError;
			pSErrorID = admin.UpdateProjectCategoryUserPermissions(categories.UserPermissions);
			if (pSErrorID != PSErrorID.NoError)
			{
				_context.Error.AddGeneralErrorTag(1920496485u, ULSCat.msoulscat_PS_Administration, string.Empty, pSErrorID);
				return;
			}
			pSErrorID = admin.UpdateProjectCategoryGroupPermissions(categories.GroupPermissions);
			if (pSErrorID != PSErrorID.NoError)
			{
				_context.Error.AddGeneralErrorTag(1920496486u, ULSCat.msoulscat_PS_Administration, string.Empty, pSErrorID);
			}
		}
		catch (SqlException ex)
		{
			_context.SendTraceTag(909469544u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Monitorable, "SqlException in UpdateProjectCategoriesDetails: {0}", ex);
		}
	}

	public void LinkResourceWithUser(Guid resUid, string account)
	{
		_context.Error.SendTraceTag(2212299u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "LinkResourceWithUser, resUid={0}, account={1}", resUid, PIIUtility.FormatForPIIScrub(account));
		if (string.IsNullOrEmpty(account))
		{
			throw new ArgumentNullException("account");
		}
		SPPrincipalInfo info;
		try
		{
			info = ClaimsHelper.ResolveAccount(_context.Site, null, account);
		}
		catch (InvalidOperationException)
		{
			_context.Error.AddGeneralErrorTag(2363531u, ULSCat.msoulscat_PS_ProjectResource, "ResolveAccount", PSErrorID.AdminNTAccountNotFound);
			return;
		}
		ExternalUserSynchronization externalUserSynchronization = new ExternalUserSynchronization(_context);
		ResourceDataSet.ResourcesRow resourcesRow = externalUserSynchronization.ResourceDataRows.FirstOrDefault((ResourceDataSet.ResourcesRow dr) => dr.RES_UID == resUid);
		if (resourcesRow == null)
		{
			_context.Error.AddGeneralErrorTag(2363532u, ULSCat.msoulscat_PS_ProjectResource, "ResUid", PSErrorID.ProjectResourceNotFound);
		}
		else if (resourcesRow.RES_TYPE != 2)
		{
			_context.Error.AddGeneralErrorTag(2363533u, ULSCat.msoulscat_PS_ProjectResource, "ResType", PSErrorID.ResourceTypeInvalid);
		}
		else
		{
			externalUserSynchronization.UpdateResource(resUid, new SPPrincipalInfoWrapper(info));
		}
	}

	public Guid[] EnsureUsersAreAssignableResources(string[] accounts, Microsoft.Office.Project.Server.Library.Resource.Type workResType)
	{
		if (accounts == null)
		{
			throw new ArgumentNullException("accounts");
		}
		if (!Resource.IsWorkResource((int)workResType))
		{
			throw new ArgumentException("resType must be a work resource type", "workResType");
		}
		_context.Error.SendTraceTag(2212300u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "EnsureUsersAreAssignableResources, accounts={0}", PIIUtility.FormatForPIIScrub(string.Join(",", accounts)));
		IExternalUser[] array = accounts.Select((string acct) => new SPPrincipalInfoWrapper(ClaimsHelper.ResolveAccount(_context.Site, null, acct))).ToArray();
		ExternalUserSynchronization externalUserSynchronizationBO = new ExternalUserSynchronization(_context);
		externalUserSynchronizationBO.CreateOrUpdateUsers(array, workResType);
		return array.Select((IExternalUser user) => externalUserSynchronizationBO.GetResUid(user)).ToArray();
	}

	public PermissionDataSet ReadGlobalPermissions()
	{
		PermissionDataSet permissionDataSet = new PermissionDataSet();
		permissionDataSet.Locale = CultureInfo.InvariantCulture;
		permissionDataSet.EnforceConstraints = false;
		PermissionDataSet permissionDataSet2 = permissionDataSet;
		Dictionary<SecurityFeatureEnum, PermissionDataSet.FeaturesRow> dictionary = new Dictionary<SecurityFeatureEnum, PermissionDataSet.FeaturesRow>();
		foreach (SecurityMetadata.GuidFieldValueAndIdentifyingAttribute<SecurityFeatureAttribute> securityFeature in SecurityMetadata.SecurityFeatures)
		{
			string wSEC_FEA_ACT_NAME = PrjAdminResourceManager.GetString(securityFeature.Attribute.TokenName, _context);
			dictionary[securityFeature.Attribute.Feature] = permissionDataSet2.Features.AddFeaturesRow(securityFeature.Value, wSEC_FEA_ACT_NAME);
		}
		foreach (SecurityMetadata.GuidFieldValueAndIdentifyingAttribute<GlobalSecurityActionAttribute> globalSecurityAction in SecurityMetadata.GlobalSecurityActions)
		{
			string wSEC_FEA_ACT_NAME2 = PrjAdminResourceManager.GetString(globalSecurityAction.Attribute.TokenName, _context);
			permissionDataSet2.Actions.AddActionsRow(globalSecurityAction.Value, wSEC_FEA_ACT_NAME2, dictionary[globalSecurityAction.Attribute.Feature]);
		}
		permissionDataSet2.AcceptChanges();
		return permissionDataSet2;
	}

	public PermissionDataSet ReadCategoryPermissions()
	{
		PermissionDataSet permissionDataSet = ReadCategoryPermissionsInternal();
		FixUpFeaturesActionsTableForFlighting(permissionDataSet.Actions);
		return permissionDataSet;
	}

	internal PermissionDataSet ReadCategoryPermissionsInternal()
	{
		PermissionDataSet permissionDataSet = new PermissionDataSet();
		permissionDataSet.Locale = CultureInfo.InvariantCulture;
		permissionDataSet.EnforceConstraints = false;
		PermissionDataSet permissionDataSet2 = permissionDataSet;
		foreach (SecurityMetadata.GuidFieldValueAndIdentifyingAttribute<SecurityFeatureAttribute> securityFeature in SecurityMetadata.SecurityFeatures)
		{
			string wSEC_FEA_ACT_NAME = PrjAdminResourceManager.GetString(securityFeature.Attribute.TokenName, _context);
			permissionDataSet2.Features.AddFeaturesRow(securityFeature.Value, wSEC_FEA_ACT_NAME);
		}
		PermissionDataSet.FeaturesRow parentFeaturesRowByFeatures_Actions = permissionDataSet2.Features.FindByWSEC_FEA_ACT_UID(PSSecurityFeature.Project);
		foreach (SecurityMetadata.GuidFieldValueAndIdentifyingAttribute<ProjectCategorySecurityActionAttribute> projectCategorySecurityAction in SecurityMetadata.ProjectCategorySecurityActions)
		{
			string wSEC_FEA_ACT_NAME2 = PrjAdminResourceManager.GetString(projectCategorySecurityAction.Attribute.TokenName, _context);
			permissionDataSet2.Actions.AddActionsRow(projectCategorySecurityAction.Value, wSEC_FEA_ACT_NAME2, parentFeaturesRowByFeatures_Actions);
		}
		parentFeaturesRowByFeatures_Actions = permissionDataSet2.Features.FindByWSEC_FEA_ACT_UID(PSSecurityFeature.Resource);
		foreach (SecurityMetadata.GuidFieldValueAndIdentifyingAttribute<ResourceCategorySecurityActionAttribute> resourceCategorySecurityAction in SecurityMetadata.ResourceCategorySecurityActions)
		{
			string wSEC_FEA_ACT_NAME3 = PrjAdminResourceManager.GetString(resourceCategorySecurityAction.Attribute.TokenName, _context);
			permissionDataSet2.Actions.AddActionsRow(resourceCategorySecurityAction.Value, wSEC_FEA_ACT_NAME3, parentFeaturesRowByFeatures_Actions);
		}
		permissionDataSet2.AcceptChanges();
		return permissionDataSet2;
	}

	public PermissionDataSet ReadProjectCategoryPermissionsAll()
	{
		PermissionDataSet permissionDataSet = (PerformPsiSecurityModeCheck() ? ReadProjectCategoryPermissionsAllInternal() : null);
		if (permissionDataSet != null)
		{
			FixUpFeaturesActionsTableForFlighting(permissionDataSet.Actions);
		}
		return permissionDataSet;
	}

	internal PermissionDataSet ReadProjectCategoryPermissionsAllInternal()
	{
		PermissionDataSet permissionDataSet = new PermissionDataSet();
		permissionDataSet.Locale = CultureInfo.InvariantCulture;
		permissionDataSet.EnforceConstraints = false;
		PermissionDataSet permissionDataSet2 = permissionDataSet;
		IEnumerable<SecurityMetadata.GuidFieldValueAndIdentifyingAttribute<ProjectCategorySecurityActionAttribute>> enumerable = SecurityMetadata.ProjectCategorySecurityActions.Where((SecurityMetadata.GuidFieldValueAndIdentifyingAttribute<ProjectCategorySecurityActionAttribute> item) => item.Attribute.IsProjectCategoryPerm);
		PermissionDataSet.FeaturesRow parentFeaturesRowByFeatures_Actions = permissionDataSet2.Features.FindByWSEC_FEA_ACT_UID(PSSecurityFeature.Project);
		foreach (SecurityMetadata.GuidFieldValueAndIdentifyingAttribute<ProjectCategorySecurityActionAttribute> item in enumerable)
		{
			string wSEC_FEA_ACT_NAME = PrjAdminResourceManager.GetString(item.Attribute.TokenName, _context);
			permissionDataSet2.Actions.AddActionsRow(item.Value, wSEC_FEA_ACT_NAME, parentFeaturesRowByFeatures_Actions);
		}
		permissionDataSet2.AcceptChanges();
		return permissionDataSet2;
	}

	private void FixUpFeaturesActionsTableForFlighting(DataTable dt)
	{
		if (dt != null && !Engagement.IsResourceEngagementsFeatureEnabled(_context))
		{
			DataRow dataRow = (from it in dt.Rows.OfType<DataRow>()
				where (Guid)it["WSEC_FEA_ACT_UID"] == PSSecurityCategoryPermission.ManageResourceRequests
				select it).FirstOrDefault();
			if (dataRow != null)
			{
				dt.Rows.Remove(dataRow);
			}
			dt.AcceptChanges();
		}
	}

	public void DeleteCategories(Guid[] categoryUids)
	{
		_context.Error.SendTraceTag(947153269u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, $"DeleteCategories. User ID = {_context.ResId}");
		if (PerformPsiSecurityModeCheck())
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)237, (ProjectEntity)19);
			DeleteCategoriesInternal(categoryUids);
		}
	}

	internal void DeleteCategoriesInternal(Guid[] categoryUids)
	{
		if (categoryUids == null)
		{
			_context.Error.AddGeneralErrorTag(909339247u, ULSCat.msoulscat_PS_Administration, "categoryUids", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		SecurityCategoriesDataSet securityCategoriesDataSet = ReadCategoryListInternal();
		ValidateNotDefaultCategories(categoryUids);
		ValidateCategoriesExist(categoryUids, securityCategoriesDataSet);
		if (!_context.Error.HasErrors)
		{
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
			SecurityEventManager.StorePostMethodsToFire storePostMethodsToFire = new SecurityEventManager.StorePostMethodsToFire(_context, serverEventManager.Security);
			SecurityCategoriesDataSet securityCategoriesDataSet2 = new SecurityCategoriesDataSet();
			foreach (Guid wSEC_CAT_UID in categoryUids)
			{
				SecurityCategoriesDataSet.SecurityCategoriesRow securityCategoriesRow = securityCategoriesDataSet.SecurityCategories.FindByWSEC_CAT_UID(wSEC_CAT_UID);
				securityCategoriesDataSet2.SecurityCategories.ImportRow(securityCategoriesRow);
				_context.Error.SendTraceTag(947153270u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, $"DeleteCategories. Category ID = {securityCategoriesRow.WSEC_CAT_UID}. Category Name = {securityCategoriesRow.WSEC_CAT_NAME}");
			}
			serverEventManager.Security.FireCategoryDeleting(_context, new CategoryDeletePreEventArgs(categoryUids, string.Empty));
			if (!_context.Error.HasErrors)
			{
				storePostMethodsToFire.AddPostMethod(SecurityEventManager.SecurityPostEventMethods.FireCategoryDeleted, new CategoryDeletePostEventArgs(categoryUids, string.Empty));
				PSPermissionSynchronizer permissionSynchronizerForCategory = GetPermissionSynchronizerForCategory(securityCategoriesDataSet2);
				_context.Dal.Operational.Admin.DeleteCategories(categoryUids);
				permissionSynchronizerForCategory.QueueSynchronizeUsers();
				storePostMethodsToFire.FireAllStoredPostMethods();
			}
		}
	}

	private void ValidateCategoriesExist(Guid[] categoryUids, SecurityCategoriesDataSet cats)
	{
		foreach (Guid guid in categoryUids)
		{
			if (cats.SecurityCategories.FindByWSEC_CAT_UID(guid) == null)
			{
				_context.Error.AddArrayItemErrorTag(909339248u, ULSCat.msoulscat_PS_Administration, guid, "categoryUids", PSErrorID.GeneralItemDoesNotExist);
			}
		}
	}

	private void ValidateGroupsExist(Guid[] groupsUids, SecurityGroupsDataSet groups)
	{
		foreach (Guid guid in groupsUids)
		{
			if (groups.SecurityGroups.FindByWSEC_GRP_UID(guid) == null)
			{
				_context.Error.AddArrayItemErrorTag(909339249u, ULSCat.msoulscat_PS_Administration, guid, "groupsUids", PSErrorID.GeneralItemDoesNotExist);
			}
		}
	}

	private void ValidateNotDefaultCategories(Guid[] categoryUids)
	{
		foreach (Guid guid in categoryUids)
		{
			if (PSSecurityCategory.IsDefault(guid))
			{
				_context.Error.AddArrayItemErrorTag(909339250u, ULSCat.msoulscat_PS_Administration, guid, "categoryUids", PSErrorID.SecurityCannotDeleteDefaultCategory);
			}
		}
	}

	[Obsolete("Organizational Permissions functionality has been removed")]
	public SecurityOrganizationalPermissionsDataSet ReadOrganizationalPermissions()
	{
		if (!PerformPsiSecurityModeCheck())
		{
			return null;
		}
		return ReadOrganizationalPermissionsInternal();
	}

	[Obsolete("Organizational Permissions functionality has been removed")]
	internal SecurityOrganizationalPermissionsDataSet ReadOrganizationalPermissionsInternal()
	{
		SecurityOrganizationalPermissionsDataSet securityOrganizationalPermissionsDataSet = new SecurityOrganizationalPermissionsDataSet();
		securityOrganizationalPermissionsDataSet.Locale = CultureInfo.InvariantCulture;
		securityOrganizationalPermissionsDataSet.EnforceConstraints = false;
		SecurityOrganizationalPermissionsDataSet securityOrganizationalPermissionsDataSet2 = securityOrganizationalPermissionsDataSet;
		Dictionary<SecurityFeatureEnum, SecurityMetadata.GuidFieldValueAndIdentifyingAttribute<SecurityFeatureAttribute>> dictionary = SecurityMetadata.SecurityFeatures.ToDictionary((SecurityMetadata.GuidFieldValueAndIdentifyingAttribute<SecurityFeatureAttribute> item) => item.Attribute.Feature);
		foreach (SecurityMetadata.GuidFieldValueAndIdentifyingAttribute<GlobalSecurityActionAttribute> globalSecurityAction in SecurityMetadata.GlobalSecurityActions)
		{
			if (globalSecurityAction.Value != PSSecurityGlobalPermission.LogOn && globalSecurityAction.Value != PSSecurityGlobalPermission.ManageServerConfiguration)
			{
				string wSEC_ACTION_NAME = PrjAdminResourceManager.GetString(globalSecurityAction.Attribute.TokenName, _context);
				SecurityMetadata.GuidFieldValueAndIdentifyingAttribute<SecurityFeatureAttribute> guidFieldValueAndIdentifyingAttribute = dictionary[globalSecurityAction.Attribute.Feature];
				string wSEC_FEATURE_NAME = PrjAdminResourceManager.GetString(guidFieldValueAndIdentifyingAttribute.Attribute.TokenName, _context);
				securityOrganizationalPermissionsDataSet2.SecurityOrganizationalPermissions.AddSecurityOrganizationalPermissionsRow(globalSecurityAction.Value, wSEC_ACTION_NAME, guidFieldValueAndIdentifyingAttribute.Value, wSEC_FEATURE_NAME, WSEC_ALLOW: true);
			}
		}
		string wSEC_FEATURE_NAME2 = PrjAdminResourceManager.GetString(SecurityMetadata.TokenNamesByFeatureActionGuid[PSSecurityFeature.Project], _context);
		foreach (SecurityMetadata.GuidFieldValueAndIdentifyingAttribute<ProjectCategorySecurityActionAttribute> projectCategorySecurityAction in SecurityMetadata.ProjectCategorySecurityActions)
		{
			string wSEC_ACTION_NAME2 = PrjAdminResourceManager.GetString(projectCategorySecurityAction.Attribute.TokenName, _context);
			securityOrganizationalPermissionsDataSet2.SecurityOrganizationalPermissions.AddSecurityOrganizationalPermissionsRow(projectCategorySecurityAction.Value, wSEC_ACTION_NAME2, PSSecurityFeature.Project, wSEC_FEATURE_NAME2, WSEC_ALLOW: true);
		}
		string wSEC_FEATURE_NAME3 = PrjAdminResourceManager.GetString(SecurityMetadata.TokenNamesByFeatureActionGuid[PSSecurityFeature.Resource], _context);
		foreach (SecurityMetadata.GuidFieldValueAndIdentifyingAttribute<ResourceCategorySecurityActionAttribute> resourceCategorySecurityAction in SecurityMetadata.ResourceCategorySecurityActions)
		{
			string wSEC_ACTION_NAME3 = PrjAdminResourceManager.GetString(resourceCategorySecurityAction.Attribute.TokenName, _context);
			securityOrganizationalPermissionsDataSet2.SecurityOrganizationalPermissions.AddSecurityOrganizationalPermissionsRow(resourceCategorySecurityAction.Value, wSEC_ACTION_NAME3, PSSecurityFeature.Resource, wSEC_FEATURE_NAME3, WSEC_ALLOW: true);
		}
		securityOrganizationalPermissionsDataSet2.AcceptChanges();
		return securityOrganizationalPermissionsDataSet2;
	}

	[Obsolete("Organizational Permissions functionality has been removed")]
	public void UpdateOrganizationalPermissions(SecurityOrganizationalPermissionsDataSet permissions)
	{
		throw new NotSupportedException("Organizational Permissions functionality is no longer available.");
	}

	private void FillPermissionConvStringColumn(DataTable table, string keyColumnName, string valColumnName)
	{
		if (table == null || table.Rows == null || table.Columns == null)
		{
			return;
		}
		DataColumn column = table.Columns[keyColumnName];
		DataColumn column2 = table.Columns[valColumnName];
		bool readOnly = table.Columns[valColumnName].ReadOnly;
		table.Columns[valColumnName].ReadOnly = false;
		foreach (DataRow row in table.Rows)
		{
			if (SecurityMetadata.TokenNamesByFeatureActionGuid.TryGetValue((Guid)row[column], out var value))
			{
				row[column2] = PrjAdminResourceManager.GetString(value, _context);
			}
			else
			{
				_context.Error.SendTraceTag(5564250u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, $"Could not find the string token for [FeatActUid={row[column]}], possible cause: missing key from dictionary.");
			}
		}
		table.Columns[valColumnName].ReadOnly = readOnly;
		table.AcceptChanges();
	}

	public SecurityTemplatesDataSet ReadTemplate(Guid templateUid)
	{
		if (!PerformPsiSecurityModeCheck())
		{
			return null;
		}
		return ReadTemplateInternal(templateUid);
	}

	internal SecurityTemplatesDataSet ReadTemplateInternal(Guid templateUid)
	{
		SecurityTemplatesDataSet securityTemplatesDataSet = _context.Dal.Operational.Admin.ReadTemplate(templateUid);
		if (securityTemplatesDataSet.SecurityTemplates.Rows.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(909339255u, ULSCat.msoulscat_PS_Administration, "Template does not exist.", PSErrorID.GeneralInvalidObject, "SecurityTemplatesDataSet");
			return null;
		}
		PrjAdminResourceManager.LocalizeColumns(securityTemplatesDataSet.SecurityTemplates, _context, "WSEC_TMPL_NAME", "WSEC_TMPL_DESC");
		return securityTemplatesDataSet;
	}

	public SecurityTemplatesDataSet ReadTemplateGlobalPermissions(Guid templateUid)
	{
		return _context.Dal.Operational.Admin.ReadTemplateGlobalPermissions(templateUid);
	}

	public SecurityTemplatesDataSet ReadTemplateCategoryPermissions(Guid templateUid)
	{
		return _context.Dal.Operational.Admin.ReadTemplateCategoryPermissions(templateUid);
	}

	public SecurityTemplatesDataSet ReadTemplateList()
	{
		if (!PerformPsiSecurityModeCheck())
		{
			return null;
		}
		return ReadTemplateListInternal();
	}

	internal SecurityTemplatesDataSet ReadTemplateListInternal()
	{
		SecurityTemplatesDataSet securityTemplatesDataSet = _context.Dal.Operational.Admin.ReadTemplateList();
		PrjAdminResourceManager.LocalizeColumns(securityTemplatesDataSet.SecurityTemplates, _context, "WSEC_TMPL_NAME");
		return securityTemplatesDataSet;
	}

	private void TransactSetTemplates(SecurityTemplatesDataSet templates, bool create)
	{
		try
		{
			AdminDal admin = _context.Dal.Operational.Admin;
			_context.Dal.BeginTransaction();
			foreach (SecurityTemplatesDataSet.SecurityTemplatesRow row in templates.SecurityTemplates.Rows)
			{
				switch (row.RowState)
				{
				case DataRowState.Unchanged:
					if (create)
					{
						_context.Error.FailNowTag(909339257u, ULSCat.msoulscat_PS_Administration);
						break;
					}
					row.SetModified();
					admin.DeleteTemplatePermissionsAll(row.WSEC_TMPL_UID);
					break;
				case DataRowState.Deleted:
				case DataRowState.Modified:
					if (create)
					{
						_context.Error.FailNowTag(946431085u, ULSCat.msoulscat_PS_Administration);
					}
					else
					{
						admin.DeleteTemplatePermissionsAll(row.WSEC_TMPL_UID);
					}
					break;
				case DataRowState.Detached:
					_context.Error.FailNowTag(946431086u, ULSCat.msoulscat_PS_Administration);
					break;
				}
			}
			SetPermissionRowsState(templates.CategoryPermissions.Rows);
			SetPermissionRowsState(templates.GlobalPermissions.Rows);
			SecurityTemplatesDataSet securityTemplatesDataSet = ReadTemplateSummariesAll();
			PrjAdminResourceManager.TrimChanges(templates.SecurityTemplates, securityTemplatesDataSet.SecurityTemplates, _context, "WSEC_TMPL_NAME", "WSEC_TMPL_DESC");
			admin.SetTemplates(templates);
			_context.Dal.CommitTransaction();
		}
		catch (Exception)
		{
			_context.Dal.RollbackTransaction();
			throw;
		}
	}

	private void SetPermissionRowsState(DataRowCollection rows)
	{
		foreach (DataRow row in rows)
		{
			switch (row.RowState)
			{
			case DataRowState.Modified:
				row.AcceptChanges();
				row.SetAdded();
				break;
			case DataRowState.Unchanged:
				row.SetAdded();
				break;
			case DataRowState.Deleted:
				rows.Remove(row);
				break;
			case DataRowState.Detached:
				_context.Error.FailNowTag(909339258u, ULSCat.msoulscat_PS_Administration);
				break;
			}
		}
	}

	public void SetTemplates(SecurityTemplatesDataSet templates)
	{
		if (PerformPsiSecurityModeCheck())
		{
			SetTemplatesInternal(templates);
		}
	}

	internal void SetTemplatesInternal(SecurityTemplatesDataSet templates)
	{
		if (templates == null)
		{
			_context.Error.AddGeneralErrorTag(909339440u, ULSCat.msoulscat_PS_Administration, "templates", PSErrorID.GeneralParameterCannotBeNull);
		}
		else
		{
			if (AnyRowsCreatedOrDeleted(templates.SecurityTemplates))
			{
				return;
			}
			Validation validation = new Validation(_context, AdminDal._SecurityTemplatesTableInfo, templates.SecurityTemplates);
			validation.ValidateChanges();
			ValidateTemplateDataSet(templates);
			if (_context.Error.HasErrors)
			{
				return;
			}
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
			SecurityEventManager.StorePostMethodsToFire storePostMethodsToFire = new SecurityEventManager.StorePostMethodsToFire(_context, serverEventManager.Security);
			serverEventManager.Security.FireTemplateUpdating(_context, new TemplateSetPreEventArgs(templates));
			if (_context.Error.HasErrors)
			{
				return;
			}
			storePostMethodsToFire.AddPostMethod(SecurityEventManager.SecurityPostEventMethods.FireTemplateUpdated, new TemplateSetPostEventArgs(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(templates.SecurityTemplates, "WSEC_TMPL_UID")));
			if (!_context.Error.HasErrors)
			{
				AuditLogger.LogAudit(_context, (SharePointAuditOperation)209, (ProjectEntity)11);
				TransactSetTemplates(templates, create: false);
				if (!_context.Error.HasErrors)
				{
					storePostMethodsToFire.FireAllStoredPostMethods();
				}
			}
		}
	}

	public void CreateTemplates(SecurityTemplatesDataSet templates)
	{
		if (PerformPsiSecurityModeCheck())
		{
			CreateTemplatesInternal(templates);
		}
	}

	internal void CreateTemplatesInternal(SecurityTemplatesDataSet templates)
	{
		if (templates == null)
		{
			_context.Error.AddGeneralErrorTag(909339441u, ULSCat.msoulscat_PS_Administration, "templates", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		Validation validation = new Validation(_context, AdminDal._SecurityTemplatesTableInfo, templates.SecurityTemplates);
		Validation.CheckDataRowStatesForCreate(templates, _context);
		validation.ValidateChanges();
		ValidateNewTemplateUidsUnique(templates);
		ValidateTemplateDataSet(templates);
		if (_context.Error.HasErrors)
		{
			return;
		}
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		SecurityEventManager.StorePostMethodsToFire storePostMethodsToFire = new SecurityEventManager.StorePostMethodsToFire(_context, serverEventManager.Security);
		serverEventManager.Security.FireTemplateCreating(_context, new TemplateCreatePreEventArgs(templates));
		if (!_context.Error.HasErrors)
		{
			storePostMethodsToFire.AddPostMethod(SecurityEventManager.SecurityPostEventMethods.FireTemplateCreated, new TemplateCreatePostEventArgs(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(templates.SecurityTemplates, "WSEC_TMPL_UID")));
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)209, (ProjectEntity)11);
			TransactSetTemplates(templates, create: true);
			if (!_context.Error.HasErrors)
			{
				storePostMethodsToFire.FireAllStoredPostMethods();
			}
		}
	}

	private Dictionary<Guid, bool> CreateGuidTable(Guid[] guids)
	{
		Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
		foreach (Guid key in guids)
		{
			if (!dictionary.ContainsKey(key))
			{
				dictionary.Add(key, value: false);
				continue;
			}
			_context.Error.AddGeneralErrorTag(947153273u, ULSCat.msoulscat_PS_Administration, "dupeIds", PSErrorID.SecurityDuplicateUid);
			dictionary = null;
			break;
		}
		return dictionary;
	}

	public void DeleteTemplates(Guid[] templateUids)
	{
		if (PerformPsiSecurityModeCheck())
		{
			DeleteTemplatesInternal(templateUids);
		}
	}

	internal void DeleteTemplatesInternal(Guid[] templateUids)
	{
		if (templateUids == null)
		{
			_context.Error.AddGeneralErrorTag(909339442u, ULSCat.msoulscat_PS_Administration, "templateUids", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		Dictionary<Guid, bool> dictionary = CreateGuidTable(templateUids);
		if (_context.Error.HasErrors)
		{
			return;
		}
		SecurityTemplatesDataSet securityTemplatesDataSet = ReadTemplateList();
		foreach (SecurityTemplatesDataSet.SecurityTemplatesRow row in securityTemplatesDataSet.SecurityTemplates.Rows)
		{
			if (dictionary.ContainsKey(row.WSEC_TMPL_UID))
			{
				dictionary[row.WSEC_TMPL_UID] = true;
			}
		}
		foreach (Guid key in dictionary.Keys)
		{
			if (!dictionary[key])
			{
				_context.Error.AddGeneralErrorTag(947153274u, ULSCat.msoulscat_PS_ProjectSecurity, null, PSErrorID.SecurityTemplateNotFound);
				return;
			}
		}
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		SecurityEventManager.StorePostMethodsToFire storePostMethodsToFire = new SecurityEventManager.StorePostMethodsToFire(_context, serverEventManager.Security);
		serverEventManager.Security.FireTemplateDeleting(_context, new TemplateDeletePreEventArgs(templateUids, string.Empty));
		if (!_context.Error.HasErrors)
		{
			storePostMethodsToFire.AddPostMethod(SecurityEventManager.SecurityPostEventMethods.FireTemplateDeleted, new TemplateDeletePostEventArgs(templateUids, string.Empty));
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)209, (ProjectEntity)11);
			_context.Dal.Operational.Admin.DeleteTemplates(templateUids);
			storePostMethodsToFire.FireAllStoredPostMethods();
		}
	}

	public SecurityTemplatesDataSet ReadTemplateSummariesAll()
	{
		SecurityTemplatesDataSet securityTemplatesDataSet = _context.Dal.Operational.Admin.ReadTemplateSummariesAll();
		PrjAdminResourceManager.LocalizeColumns(securityTemplatesDataSet.SecurityTemplates, _context, "WSEC_TMPL_NAME", "WSEC_TMPL_DESC");
		return securityTemplatesDataSet;
	}

	private void ValidateCategoryUidsUnique(Guid[] categoryUids)
	{
		Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
		SecurityCategoriesDataSet securityCategoriesDataSet = ReadCategoryListInternal();
		foreach (SecurityCategoriesDataSet.SecurityCategoriesRow securityCategory in securityCategoriesDataSet.SecurityCategories)
		{
			dictionary[securityCategory.WSEC_CAT_UID] = true;
		}
		SecurityProjectCategoriesDataSet securityProjectCategoriesDataSet = _context.Dal.Operational.Admin.ReadProjectCategoryList();
		foreach (SecurityProjectCategoriesDataSet.ProjectCategoriesRow projectCategory in securityProjectCategoriesDataSet.ProjectCategories)
		{
			dictionary[projectCategory.WSEC_CAT_UID] = true;
		}
		foreach (Guid guid in categoryUids)
		{
			if (dictionary.ContainsKey(guid))
			{
				_context.Error.AddArrayItemErrorTag(1920496487u, ULSCat.msoulscat_PS_Administration, guid, "category uids", PSErrorID.SecurityDuplicateCategoryUid);
			}
			else
			{
				dictionary.Add(guid, value: true);
			}
		}
	}

	private void ValidateCategoryRules(SecurityCategoriesDataSet categories)
	{
		Guid[] array = new Guid[2]
		{
			PSSecurityObjectType.Project,
			PSSecurityObjectType.Resource
		};
		int[] array2 = new int[2] { 1, 1 };
		int[] array3 = new int[2];
		int[] array4 = array3;
		int[] array5 = new int[2] { 1, 1 };
		foreach (SecurityCategoriesDataSet.SecurityCategoriesRow securityCategory in categories.SecurityCategories)
		{
			if (securityCategory.RowState == DataRowState.Deleted)
			{
				continue;
			}
			for (int i = 0; i < array.Length; i++)
			{
				DataRow dataRow = categories.SecurityCategoryRules.FindByWSEC_CAT_UIDWSEC_OBJ_TYPE_UIDWSEC_OBJ_RULE_TYPE(securityCategory.WSEC_CAT_UID, array[i], array4[i]);
				DataRow dataRow2 = categories.SecurityCategoryRules.FindByWSEC_CAT_UIDWSEC_OBJ_TYPE_UIDWSEC_OBJ_RULE_TYPE(securityCategory.WSEC_CAT_UID, array[i], array5[i]);
				if (dataRow != null && dataRow2 != null)
				{
					dataRow2.Delete();
				}
				else if (dataRow == null && dataRow2 == null)
				{
					categories.SecurityCategoryRules.AddSecurityCategoryRulesRow(securityCategory.WSEC_CAT_UID, array[i], array2[i]);
				}
			}
		}
		foreach (SecurityCategoriesDataSet.SecurityCategoryRulesRow securityCategoryRule in categories.SecurityCategoryRules)
		{
			if (securityCategoryRule.RowState != DataRowState.Deleted && ((securityCategoryRule.WSEC_OBJ_TYPE_UID == PSSecurityObjectType.Project && !Enum.IsDefined(typeof(ProjectSecurityRules), (ProjectSecurityRules)securityCategoryRule.WSEC_OBJ_RULE_TYPE) && (SecurityMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer || !Enum.IsDefined(typeof(InternalProjectSecurityRules), (InternalProjectSecurityRules)securityCategoryRule.WSEC_OBJ_RULE_TYPE))) || (securityCategoryRule.WSEC_OBJ_TYPE_UID == PSSecurityObjectType.Resource && !Enum.IsDefined(typeof(ResourceSecurityRules), (ResourceSecurityRules)securityCategoryRule.WSEC_OBJ_RULE_TYPE))))
			{
				_context.Error.AddRowErrorTag(909339448u, ULSCat.msoulscat_PS_Administration, securityCategoryRule, PSErrorID.SecurityInvalidSecurityRule);
			}
		}
	}

	private void ValidateNewGroupUidsUnique(SecurityGroupsDataSet ds)
	{
		SecurityGroupsDataSet securityGroupsDataSet = ReadGroupListInternal();
		if (_context.Error.HasErrors)
		{
			return;
		}
		foreach (SecurityGroupsDataSet.SecurityGroupsRow securityGroup in ds.SecurityGroups)
		{
			if (securityGroup.RowState != DataRowState.Deleted)
			{
				if (ds.SecurityGroups.Select(string.Concat("WSEC_GRP_UID='", securityGroup.WSEC_GRP_UID, "'")).Length != 1)
				{
					_context.Error.AddRowErrorTag(909339496u, ULSCat.msoulscat_PS_Administration, securityGroup, PSErrorID.SecurityDuplicateGroupUid);
				}
				if (securityGroupsDataSet.SecurityGroups.FindByWSEC_GRP_UID(securityGroup.WSEC_GRP_UID) != null)
				{
					_context.Error.AddRowErrorTag(909339497u, ULSCat.msoulscat_PS_Administration, securityGroup, PSErrorID.SecurityDuplicateGroupUid);
				}
			}
		}
	}

	private void ValidateNewTemplateUidsUnique(SecurityTemplatesDataSet ds)
	{
		SecurityTemplatesDataSet securityTemplatesDataSet = ReadTemplateList();
		if (_context.Error.HasErrors)
		{
			return;
		}
		foreach (SecurityTemplatesDataSet.SecurityTemplatesRow securityTemplate in ds.SecurityTemplates)
		{
			if (securityTemplate.RowState != DataRowState.Deleted)
			{
				if (ds.SecurityTemplates.Select(string.Concat("WSEC_TMPL_UID='", securityTemplate.WSEC_TMPL_UID, "'")).Length != 1)
				{
					_context.Error.AddRowErrorTag(909339500u, ULSCat.msoulscat_PS_Administration, securityTemplate, PSErrorID.SecurityDuplicateTemplateUid);
				}
				if (securityTemplatesDataSet.SecurityTemplates.FindByWSEC_TMPL_UID(securityTemplate.WSEC_TMPL_UID) != null)
				{
					_context.Error.AddRowErrorTag(909339501u, ULSCat.msoulscat_PS_Administration, securityTemplate, PSErrorID.SecurityDuplicateTemplateUid);
				}
			}
		}
	}

	public DataSet ReadUserEffectiveRights(Microsoft.Office.Project.Server.Library.Security.EffectiveRightsPermissionType permissionType, Guid resUid, Guid securityObjectTypeUid, Guid securityObjectUid, int viewType, int lcid)
	{
		DataSet dataSet = null;
		switch (permissionType)
		{
		case Microsoft.Office.Project.Server.Library.Security.EffectiveRightsPermissionType.Global:
			dataSet = _context.Dal.Security.ReadUserEffectiveRightsWithGlobalPermissions_NONCLAIMSCOMPLIANT(resUid);
			PrjAdminResourceManager.LocalizeColumns(dataSet.Tables[1], _context, "WSEC_PRINCIPAL_NAME");
			break;
		case Microsoft.Office.Project.Server.Library.Security.EffectiveRightsPermissionType.Project:
		case Microsoft.Office.Project.Server.Library.Security.EffectiveRightsPermissionType.Resource:
			dataSet = _context.Dal.Security.ReadUserEffectiveRightsWithCategoryPermissions_NONCLAIMSCOMPLIANT(resUid, securityObjectTypeUid, securityObjectUid);
			FillPermissionConvStringColumn(dataSet.Tables[2], "WSEC_FEA_ACT_UID", "WSEC_FEA_ACT_NAME");
			PrjAdminResourceManager.LocalizeColumns(dataSet.Tables[1], _context, "WSEC_CAT_NAME");
			PrjAdminResourceManager.LocalizeColumns(dataSet.Tables[3], _context, "WSEC_PRINCIPAL_NAME");
			FixUpFeaturesActionsTableForFlighting(dataSet.Tables[2]);
			break;
		case Microsoft.Office.Project.Server.Library.Security.EffectiveRightsPermissionType.View:
			dataSet = _context.Dal.Security.ReadUserEffectiveRightsWithViews_NONCLAIMSCOMPLIANT(resUid, viewType);
			PrjAdminResourceManager.LocalizeColumns(dataSet.Tables[1], _context, "WSEC_CAT_NAME");
			View.LocalizeViewNameAndDescriptionColumns(dataSet.Tables[2], _context);
			break;
		}
		return dataSet;
	}

	public string ReadUserEffectiveRightsJson(int permissionType, Guid resUid, Guid securityObjectUid, int viewType)
	{
		EffectiveRightsQueryInfo effectiveRightsQueryInfo = new EffectiveRightsQueryInfo(_context, this, (Microsoft.Office.Project.Server.Library.Security.EffectiveRightsPermissionType)permissionType, resUid, securityObjectUid, (ViewConstants.ViewType)viewType);
		JsGridSerializerArguments jsGridSerializerArguments = new JsGridSerializerArguments();
		jsGridSerializerArguments.PagingInfo = null;
		jsGridSerializerArguments.GroupSchemeUid = Microsoft.Office.Project.Server.Library.Admin.GenericGroupSchemeUid;
		if (effectiveRightsQueryInfo.PermissionType == Microsoft.Office.Project.Server.Library.Security.EffectiveRightsPermissionType.View)
		{
			jsGridSerializerArguments.GroupColumnNames = new string[2] { "WVIEW_TYPE", "WVIEW_NAME" };
		}
		else
		{
			jsGridSerializerArguments.GroupColumnNames = new string[2] { "WSEC_FEA_AREA_NAME", "WSEC_FEA_ACT_NAME" };
		}
		ProjectGridSerializerPopulator projectGridSerializerPopulator = new ProjectGridSerializerPopulator(effectiveRightsQueryInfo, null, jsGridSerializerArguments);
		projectGridSerializerPopulator.PopulateSerializer();
		GridSerializer serializer = projectGridSerializerPopulator.Serializer;
		RegisterEffectiveRightsLookupTypes(serializer, effectiveRightsQueryInfo);
		serializer.GridColumns = effectiveRightsQueryInfo.GridColumns;
		return Serializer.Shared.SerializeToJson((object)serializer);
	}

	private static void RegisterEffectiveRightsLookupTypes(GridSerializer gs, EffectiveRightsQueryInfo queryInfo)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		ValueLocalizer val = null;
		GridField val2 = gs.GridFieldMap["WSEC_RIGHT_MASK"];
		string text = (val2.PropertyTypeId = "RightMaskPropType");
		string text3 = text;
		val2.SerializeDataValue = true;
		val2.SerializeLocalizedValue = true;
		val2.Localizer = (ValueLocalizer)((DataRow row, object toConvert) => queryInfo.RightMaskLookup.First((LookupTypeItem l) => l.Value.Equals((Microsoft.Office.Project.Server.Library.Security.EffectiveRightMask)(double)toConvert)).LocalString);
		LookupTypeInfo val3 = new LookupTypeInfo(text3, (IEnumerable<LookupTypeItem>)queryInfo.RightMaskLookup);
		val3.ShowImage = true;
		val3.ShowText = false;
		gs.RegisterPropLookupType(val3);
		if (!gs.GridFieldMap.ContainsKey("WVIEW_TYPE"))
		{
			return;
		}
		val2 = gs.GridFieldMap["WVIEW_TYPE"];
		text3 = "ViewTypePropType";
		val2.SerializeDataValue = true;
		val2.SerializeLocalizedValue = true;
		GridField obj = val2;
		if (val == null)
		{
			val = (ValueLocalizer)((DataRow row, object toConvert) => queryInfo.ViewTypeLookup.First((LookupTypeItem l) => l.Value.Equals((ViewConstants.ViewType)(double)toConvert)).LocalString);
		}
		obj.Localizer = val;
		LookupTypeInfo val4 = new LookupTypeInfo(text3, (IEnumerable<LookupTypeItem>)queryInfo.RightMaskLookup);
		val4.ShowImage = false;
		val4.ShowText = true;
		gs.RegisterPropLookupType(val4);
	}

	public void InvokeSharePointPermissionModeSync(SharePointPermissionModeSyncType syncType)
	{
		_context.Error.SendTraceTag(313440u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "Entering ProjectServerUserSync");
		if (SecurityMode != Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint)
		{
			_context.Error.AddGeneralErrorTag(264385u, ULSCat.msoulscat_PS_ProjectSecurity, "Security Mode", PSErrorID.GeneralInvalidOperation);
			_context.Error.SendTraceTag(313441u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "ProjectServerUserSync is only allowed in SharePoint security mode");
		}
		else
		{
			_context.Security.RunWithElevatedProjectServerPermissions(delegate
			{
				_spSecurityModeLogic.Value.InvokeSharePointPermissionModeSync(syncType);
			});
		}
	}

	public Microsoft.Office.Project.Server.Library.Security.PermissionMode ReadPermissionMode()
	{
		return SecurityMode;
	}

	public void SetPermissionMode(Microsoft.Office.Project.Server.Library.Security.PermissionMode newMode)
	{
		SecurityMode = newMode;
	}

	public DataSet ReadSPGroupLinkInfo()
	{
		DataSet dataSet = _context.Dal.Operational.Security.ReadSPGroupLinkInfo(null, includeMembers: false);
		PrjAdminResourceManager.LocalizeColumns(dataSet.Tables["GROUPS"], _context, "WSEC_GRP_NAME");
		dataSet.Tables.Remove("GROUP_MEMBERS");
		return dataSet;
	}

	public bool PerformPsiSecurityModeCheck()
	{
		if (SecurityMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint)
		{
			_context.Error.AddGeneralErrorTag(264386u, ULSCat.msoulscat_PS_ProjectSecurity, "SecurityMode", PSErrorID.GeneralInvalidOperation);
			ULS.SendTraceWithCallStackTag(313442u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "This operation is only allowed in ProjectServer security mode");
			return false;
		}
		return true;
	}

	internal void ExecutePermissionsSyncTimerJob()
	{
		_spSecurityModeLogic.Value.PerformIncrementalSync();
	}

	internal void InitializePermissionModeInPostProvisioning()
	{
		_spSecurityModeLogic.Value.InitializePermissionModeInPostProvisioning();
	}

	internal void HandlePWAWebFeatureActivation(SPWeb web)
	{
		_context.Security.RunWithElevatedProjectServerPermissions(delegate
		{
			_spSecurityModeLogic.Value.InitializePWASiteSecurity(web);
		});
	}

	internal void HandleProjectSiteFeatureActivation(SPWeb web)
	{
		_context.Security.RunWithElevatedProjectServerPermissions(delegate
		{
			_spSecurityModeLogic.Value.HandleProjectSiteFeatureActivation(web);
		});
	}
}
