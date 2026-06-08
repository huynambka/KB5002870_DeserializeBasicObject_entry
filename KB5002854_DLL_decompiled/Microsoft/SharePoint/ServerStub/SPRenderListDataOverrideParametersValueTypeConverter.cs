using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ServerStub;

[ValueTypeConverter(typeof(SPRenderListDataOverrideParameters), TargetTypeId = "{ad0885e6-0f16-4694-9397-058c65376fb7}")]
internal class SPRenderListDataOverrideParametersValueTypeConverter : ValueTypeConverter
{
	protected override Type TargetType => typeof(SPRenderListDataOverrideParameters);

	protected override string TargetTypeScriptClientFullName => "SP.RenderListDataOverrideParameters";

	protected override ClientLibraryTargets ClientLibraryTargets => ClientLibraryTargets.All;

	protected override object CreateFromXml(XmlNode node, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPRenderListDataOverrideParameters obj = new SPRenderListDataOverrideParameters();
		return (object)(SPRenderListDataOverrideParameters)InitFromXml(obj, node, proxyContext);
	}

	protected override object InitFromXml(object target, XmlNode parentNode, ProxyContext proxyContext)
	{
		target = base.InitFromXml(target, parentNode, proxyContext);
		SPRenderListDataOverrideParameters val = (SPRenderListDataOverrideParameters)((target is SPRenderListDataOverrideParameters) ? target : null);
		if (val != null)
		{
			foreach (XmlNode item in parentNode)
			{
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null)
				{
					switch (xmlAttribute.Value)
					{
					case "CascDelWarnMessage":
						val.CascDelWarnMessage = DataConverter.ToString(item, proxyContext);
						break;
					case "CustomAction":
						val.CustomAction = DataConverter.ToString(item, proxyContext);
						break;
					case "DrillDown":
						val.DrillDown = DataConverter.ToString(item, proxyContext);
						break;
					case "Field":
						val.Field = DataConverter.ToString(item, proxyContext);
						break;
					case "FieldInternalName":
						val.FieldInternalName = DataConverter.ToString(item, proxyContext);
						break;
					case "Filter":
						val.Filter = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterData":
						val.FilterData = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterData1":
						val.FilterData1 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterData10":
						val.FilterData10 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterData2":
						val.FilterData2 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterData3":
						val.FilterData3 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterData4":
						val.FilterData4 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterData5":
						val.FilterData5 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterData6":
						val.FilterData6 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterData7":
						val.FilterData7 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterData8":
						val.FilterData8 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterData9":
						val.FilterData9 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterField":
						val.FilterField = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterField1":
						val.FilterField1 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterField10":
						val.FilterField10 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterField2":
						val.FilterField2 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterField3":
						val.FilterField3 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterField4":
						val.FilterField4 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterField5":
						val.FilterField5 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterField6":
						val.FilterField6 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterField7":
						val.FilterField7 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterField8":
						val.FilterField8 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterField9":
						val.FilterField9 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterFields":
						val.FilterFields = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterFields1":
						val.FilterFields1 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterFields10":
						val.FilterFields10 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterFields2":
						val.FilterFields2 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterFields3":
						val.FilterFields3 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterFields4":
						val.FilterFields4 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterFields5":
						val.FilterFields5 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterFields6":
						val.FilterFields6 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterFields7":
						val.FilterFields7 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterFields8":
						val.FilterFields8 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterFields9":
						val.FilterFields9 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterLookupId":
						val.FilterLookupId = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterLookupId1":
						val.FilterLookupId1 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterLookupId10":
						val.FilterLookupId10 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterLookupId2":
						val.FilterLookupId2 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterLookupId3":
						val.FilterLookupId3 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterLookupId4":
						val.FilterLookupId4 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterLookupId5":
						val.FilterLookupId5 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterLookupId6":
						val.FilterLookupId6 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterLookupId7":
						val.FilterLookupId7 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterLookupId8":
						val.FilterLookupId8 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterLookupId9":
						val.FilterLookupId9 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterOp":
						val.FilterOp = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterOp1":
						val.FilterOp1 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterOp10":
						val.FilterOp10 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterOp2":
						val.FilterOp2 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterOp3":
						val.FilterOp3 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterOp4":
						val.FilterOp4 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterOp5":
						val.FilterOp5 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterOp6":
						val.FilterOp6 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterOp7":
						val.FilterOp7 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterOp8":
						val.FilterOp8 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterOp9":
						val.FilterOp9 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterValue":
						val.FilterValue = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterValue1":
						val.FilterValue1 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterValue10":
						val.FilterValue10 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterValue2":
						val.FilterValue2 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterValue3":
						val.FilterValue3 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterValue4":
						val.FilterValue4 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterValue5":
						val.FilterValue5 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterValue6":
						val.FilterValue6 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterValue7":
						val.FilterValue7 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterValue8":
						val.FilterValue8 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterValue9":
						val.FilterValue9 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterValues":
						val.FilterValues = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterValues1":
						val.FilterValues1 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterValues10":
						val.FilterValues10 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterValues2":
						val.FilterValues2 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterValues3":
						val.FilterValues3 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterValues4":
						val.FilterValues4 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterValues5":
						val.FilterValues5 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterValues6":
						val.FilterValues6 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterValues7":
						val.FilterValues7 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterValues8":
						val.FilterValues8 = DataConverter.ToString(item, proxyContext);
						break;
					case "FilterValues9":
						val.FilterValues9 = DataConverter.ToString(item, proxyContext);
						break;
					case "GroupString":
						val.GroupString = DataConverter.ToString(item, proxyContext);
						break;
					case "HasOverrideSelectCommand":
						val.HasOverrideSelectCommand = DataConverter.ToString(item, proxyContext);
						break;
					case "ID":
						val.ID = DataConverter.ToString(item, proxyContext);
						break;
					case "InplaceFullListSearch":
						val.InplaceFullListSearch = DataConverter.ToString(item, proxyContext);
						break;
					case "InplaceSearchQuery":
						val.InplaceSearchQuery = DataConverter.ToString(item, proxyContext);
						break;
					case "IsCSR":
						val.IsCSR = DataConverter.ToString(item, proxyContext);
						break;
					case "IsGroupRender":
						val.IsGroupRender = DataConverter.ToString(item, proxyContext);
						break;
					case "IsXslView":
						val.IsXslView = DataConverter.ToString(item, proxyContext);
						break;
					case "ListViewPageUrl":
						val.ListViewPageUrl = DataConverter.ToString(item, proxyContext);
						break;
					case "OverrideScope":
						val.OverrideScope = DataConverter.ToString(item, proxyContext);
						break;
					case "OverrideSelectCommand":
						val.OverrideSelectCommand = DataConverter.ToString(item, proxyContext);
						break;
					case "PageFirstRow":
						val.PageFirstRow = DataConverter.ToString(item, proxyContext);
						break;
					case "PageLastRow":
						val.PageLastRow = DataConverter.ToString(item, proxyContext);
						break;
					case "RootFolder":
						val.RootFolder = DataConverter.ToString(item, proxyContext);
						break;
					case "SortDir":
						val.SortDir = DataConverter.ToString(item, proxyContext);
						break;
					case "SortDir1":
						val.SortDir1 = DataConverter.ToString(item, proxyContext);
						break;
					case "SortDir10":
						val.SortDir10 = DataConverter.ToString(item, proxyContext);
						break;
					case "SortDir2":
						val.SortDir2 = DataConverter.ToString(item, proxyContext);
						break;
					case "SortDir3":
						val.SortDir3 = DataConverter.ToString(item, proxyContext);
						break;
					case "SortDir4":
						val.SortDir4 = DataConverter.ToString(item, proxyContext);
						break;
					case "SortDir5":
						val.SortDir5 = DataConverter.ToString(item, proxyContext);
						break;
					case "SortDir6":
						val.SortDir6 = DataConverter.ToString(item, proxyContext);
						break;
					case "SortDir7":
						val.SortDir7 = DataConverter.ToString(item, proxyContext);
						break;
					case "SortDir8":
						val.SortDir8 = DataConverter.ToString(item, proxyContext);
						break;
					case "SortDir9":
						val.SortDir9 = DataConverter.ToString(item, proxyContext);
						break;
					case "SortField":
						val.SortField = DataConverter.ToString(item, proxyContext);
						break;
					case "SortField1":
						val.SortField1 = DataConverter.ToString(item, proxyContext);
						break;
					case "SortField10":
						val.SortField10 = DataConverter.ToString(item, proxyContext);
						break;
					case "SortField2":
						val.SortField2 = DataConverter.ToString(item, proxyContext);
						break;
					case "SortField3":
						val.SortField3 = DataConverter.ToString(item, proxyContext);
						break;
					case "SortField4":
						val.SortField4 = DataConverter.ToString(item, proxyContext);
						break;
					case "SortField5":
						val.SortField5 = DataConverter.ToString(item, proxyContext);
						break;
					case "SortField6":
						val.SortField6 = DataConverter.ToString(item, proxyContext);
						break;
					case "SortField7":
						val.SortField7 = DataConverter.ToString(item, proxyContext);
						break;
					case "SortField8":
						val.SortField8 = DataConverter.ToString(item, proxyContext);
						break;
					case "SortField9":
						val.SortField9 = DataConverter.ToString(item, proxyContext);
						break;
					case "SortFields":
						val.SortFields = DataConverter.ToString(item, proxyContext);
						break;
					case "SortFieldValues":
						val.SortFieldValues = DataConverter.ToString(item, proxyContext);
						break;
					case "View":
						val.View = DataConverter.ToString(item, proxyContext);
						break;
					case "ViewCount":
						val.ViewCount = DataConverter.ToString(item, proxyContext);
						break;
					case "ViewId":
						val.ViewId = DataConverter.ToString(item, proxyContext);
						break;
					case "ViewPath":
						val.ViewPath = DataConverter.ToString(item, proxyContext);
						break;
					case "WebPartId":
						val.WebPartId = DataConverter.ToString(item, proxyContext);
						break;
					}
				}
			}
		}
		return val;
	}

	protected override object CreateFrom(NamedClientValueCollection values, ProxyContext proxyContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		SPRenderListDataOverrideParameters target = new SPRenderListDataOverrideParameters();
		return (object)(SPRenderListDataOverrideParameters)InitFrom(target, values, proxyContext);
	}

	protected override object GetProperty(object target, string propName, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRenderListDataOverrideParameters val = (SPRenderListDataOverrideParameters)((target is SPRenderListDataOverrideParameters) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		propName = GetMemberName(propName, proxyContext);
		return propName switch
		{
			"CascDelWarnMessage" => val.CascDelWarnMessage, 
			"CustomAction" => val.CustomAction, 
			"DrillDown" => val.DrillDown, 
			"Field" => val.Field, 
			"FieldInternalName" => val.FieldInternalName, 
			"Filter" => val.Filter, 
			"FilterData" => val.FilterData, 
			"FilterData1" => val.FilterData1, 
			"FilterData10" => val.FilterData10, 
			"FilterData2" => val.FilterData2, 
			"FilterData3" => val.FilterData3, 
			"FilterData4" => val.FilterData4, 
			"FilterData5" => val.FilterData5, 
			"FilterData6" => val.FilterData6, 
			"FilterData7" => val.FilterData7, 
			"FilterData8" => val.FilterData8, 
			"FilterData9" => val.FilterData9, 
			"FilterField" => val.FilterField, 
			"FilterField1" => val.FilterField1, 
			"FilterField10" => val.FilterField10, 
			"FilterField2" => val.FilterField2, 
			"FilterField3" => val.FilterField3, 
			"FilterField4" => val.FilterField4, 
			"FilterField5" => val.FilterField5, 
			"FilterField6" => val.FilterField6, 
			"FilterField7" => val.FilterField7, 
			"FilterField8" => val.FilterField8, 
			"FilterField9" => val.FilterField9, 
			"FilterFields" => val.FilterFields, 
			"FilterFields1" => val.FilterFields1, 
			"FilterFields10" => val.FilterFields10, 
			"FilterFields2" => val.FilterFields2, 
			"FilterFields3" => val.FilterFields3, 
			"FilterFields4" => val.FilterFields4, 
			"FilterFields5" => val.FilterFields5, 
			"FilterFields6" => val.FilterFields6, 
			"FilterFields7" => val.FilterFields7, 
			"FilterFields8" => val.FilterFields8, 
			"FilterFields9" => val.FilterFields9, 
			"FilterLookupId" => val.FilterLookupId, 
			"FilterLookupId1" => val.FilterLookupId1, 
			"FilterLookupId10" => val.FilterLookupId10, 
			"FilterLookupId2" => val.FilterLookupId2, 
			"FilterLookupId3" => val.FilterLookupId3, 
			"FilterLookupId4" => val.FilterLookupId4, 
			"FilterLookupId5" => val.FilterLookupId5, 
			"FilterLookupId6" => val.FilterLookupId6, 
			"FilterLookupId7" => val.FilterLookupId7, 
			"FilterLookupId8" => val.FilterLookupId8, 
			"FilterLookupId9" => val.FilterLookupId9, 
			"FilterOp" => val.FilterOp, 
			"FilterOp1" => val.FilterOp1, 
			"FilterOp10" => val.FilterOp10, 
			"FilterOp2" => val.FilterOp2, 
			"FilterOp3" => val.FilterOp3, 
			"FilterOp4" => val.FilterOp4, 
			"FilterOp5" => val.FilterOp5, 
			"FilterOp6" => val.FilterOp6, 
			"FilterOp7" => val.FilterOp7, 
			"FilterOp8" => val.FilterOp8, 
			"FilterOp9" => val.FilterOp9, 
			"FilterValue" => val.FilterValue, 
			"FilterValue1" => val.FilterValue1, 
			"FilterValue10" => val.FilterValue10, 
			"FilterValue2" => val.FilterValue2, 
			"FilterValue3" => val.FilterValue3, 
			"FilterValue4" => val.FilterValue4, 
			"FilterValue5" => val.FilterValue5, 
			"FilterValue6" => val.FilterValue6, 
			"FilterValue7" => val.FilterValue7, 
			"FilterValue8" => val.FilterValue8, 
			"FilterValue9" => val.FilterValue9, 
			"FilterValues" => val.FilterValues, 
			"FilterValues1" => val.FilterValues1, 
			"FilterValues10" => val.FilterValues10, 
			"FilterValues2" => val.FilterValues2, 
			"FilterValues3" => val.FilterValues3, 
			"FilterValues4" => val.FilterValues4, 
			"FilterValues5" => val.FilterValues5, 
			"FilterValues6" => val.FilterValues6, 
			"FilterValues7" => val.FilterValues7, 
			"FilterValues8" => val.FilterValues8, 
			"FilterValues9" => val.FilterValues9, 
			"GroupString" => val.GroupString, 
			"HasOverrideSelectCommand" => val.HasOverrideSelectCommand, 
			"ID" => val.ID, 
			"InplaceFullListSearch" => val.InplaceFullListSearch, 
			"InplaceSearchQuery" => val.InplaceSearchQuery, 
			"IsCSR" => val.IsCSR, 
			"IsGroupRender" => val.IsGroupRender, 
			"IsXslView" => val.IsXslView, 
			"ListViewPageUrl" => val.ListViewPageUrl, 
			"OverrideScope" => val.OverrideScope, 
			"OverrideSelectCommand" => val.OverrideSelectCommand, 
			"PageFirstRow" => val.PageFirstRow, 
			"PageLastRow" => val.PageLastRow, 
			"RootFolder" => val.RootFolder, 
			"SortDir" => val.SortDir, 
			"SortDir1" => val.SortDir1, 
			"SortDir10" => val.SortDir10, 
			"SortDir2" => val.SortDir2, 
			"SortDir3" => val.SortDir3, 
			"SortDir4" => val.SortDir4, 
			"SortDir5" => val.SortDir5, 
			"SortDir6" => val.SortDir6, 
			"SortDir7" => val.SortDir7, 
			"SortDir8" => val.SortDir8, 
			"SortDir9" => val.SortDir9, 
			"SortField" => val.SortField, 
			"SortField1" => val.SortField1, 
			"SortField10" => val.SortField10, 
			"SortField2" => val.SortField2, 
			"SortField3" => val.SortField3, 
			"SortField4" => val.SortField4, 
			"SortField5" => val.SortField5, 
			"SortField6" => val.SortField6, 
			"SortField7" => val.SortField7, 
			"SortField8" => val.SortField8, 
			"SortField9" => val.SortField9, 
			"SortFields" => val.SortFields, 
			"SortFieldValues" => val.SortFieldValues, 
			"View" => val.View, 
			"ViewCount" => val.ViewCount, 
			"ViewId" => val.ViewId, 
			"ViewPath" => val.ViewPath, 
			"WebPartId" => val.WebPartId, 
			_ => base.GetProperty(target, propName, proxyContext), 
		};
	}

	protected override void SetProperty(object target, string propName, ClientValue propValue, ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		SPRenderListDataOverrideParameters val = (SPRenderListDataOverrideParameters)((target is SPRenderListDataOverrideParameters) ? target : null);
		if (val == null)
		{
			throw new ArgumentNullException("target");
		}
		if (propName == null)
		{
			throw new ArgumentNullException("propName");
		}
		if (propValue == null)
		{
			throw new ArgumentNullException("propValue");
		}
		propName = GetMemberName(propName, proxyContext);
		switch (propName)
		{
		case "CascDelWarnMessage":
			val.CascDelWarnMessage = propValue.ConvertTo<string>();
			break;
		case "CustomAction":
			val.CustomAction = propValue.ConvertTo<string>();
			break;
		case "DrillDown":
			val.DrillDown = propValue.ConvertTo<string>();
			break;
		case "Field":
			val.Field = propValue.ConvertTo<string>();
			break;
		case "FieldInternalName":
			val.FieldInternalName = propValue.ConvertTo<string>();
			break;
		case "Filter":
			val.Filter = propValue.ConvertTo<string>();
			break;
		case "FilterData":
			val.FilterData = propValue.ConvertTo<string>();
			break;
		case "FilterData1":
			val.FilterData1 = propValue.ConvertTo<string>();
			break;
		case "FilterData10":
			val.FilterData10 = propValue.ConvertTo<string>();
			break;
		case "FilterData2":
			val.FilterData2 = propValue.ConvertTo<string>();
			break;
		case "FilterData3":
			val.FilterData3 = propValue.ConvertTo<string>();
			break;
		case "FilterData4":
			val.FilterData4 = propValue.ConvertTo<string>();
			break;
		case "FilterData5":
			val.FilterData5 = propValue.ConvertTo<string>();
			break;
		case "FilterData6":
			val.FilterData6 = propValue.ConvertTo<string>();
			break;
		case "FilterData7":
			val.FilterData7 = propValue.ConvertTo<string>();
			break;
		case "FilterData8":
			val.FilterData8 = propValue.ConvertTo<string>();
			break;
		case "FilterData9":
			val.FilterData9 = propValue.ConvertTo<string>();
			break;
		case "FilterField":
			val.FilterField = propValue.ConvertTo<string>();
			break;
		case "FilterField1":
			val.FilterField1 = propValue.ConvertTo<string>();
			break;
		case "FilterField10":
			val.FilterField10 = propValue.ConvertTo<string>();
			break;
		case "FilterField2":
			val.FilterField2 = propValue.ConvertTo<string>();
			break;
		case "FilterField3":
			val.FilterField3 = propValue.ConvertTo<string>();
			break;
		case "FilterField4":
			val.FilterField4 = propValue.ConvertTo<string>();
			break;
		case "FilterField5":
			val.FilterField5 = propValue.ConvertTo<string>();
			break;
		case "FilterField6":
			val.FilterField6 = propValue.ConvertTo<string>();
			break;
		case "FilterField7":
			val.FilterField7 = propValue.ConvertTo<string>();
			break;
		case "FilterField8":
			val.FilterField8 = propValue.ConvertTo<string>();
			break;
		case "FilterField9":
			val.FilterField9 = propValue.ConvertTo<string>();
			break;
		case "FilterFields":
			val.FilterFields = propValue.ConvertTo<string>();
			break;
		case "FilterFields1":
			val.FilterFields1 = propValue.ConvertTo<string>();
			break;
		case "FilterFields10":
			val.FilterFields10 = propValue.ConvertTo<string>();
			break;
		case "FilterFields2":
			val.FilterFields2 = propValue.ConvertTo<string>();
			break;
		case "FilterFields3":
			val.FilterFields3 = propValue.ConvertTo<string>();
			break;
		case "FilterFields4":
			val.FilterFields4 = propValue.ConvertTo<string>();
			break;
		case "FilterFields5":
			val.FilterFields5 = propValue.ConvertTo<string>();
			break;
		case "FilterFields6":
			val.FilterFields6 = propValue.ConvertTo<string>();
			break;
		case "FilterFields7":
			val.FilterFields7 = propValue.ConvertTo<string>();
			break;
		case "FilterFields8":
			val.FilterFields8 = propValue.ConvertTo<string>();
			break;
		case "FilterFields9":
			val.FilterFields9 = propValue.ConvertTo<string>();
			break;
		case "FilterLookupId":
			val.FilterLookupId = propValue.ConvertTo<string>();
			break;
		case "FilterLookupId1":
			val.FilterLookupId1 = propValue.ConvertTo<string>();
			break;
		case "FilterLookupId10":
			val.FilterLookupId10 = propValue.ConvertTo<string>();
			break;
		case "FilterLookupId2":
			val.FilterLookupId2 = propValue.ConvertTo<string>();
			break;
		case "FilterLookupId3":
			val.FilterLookupId3 = propValue.ConvertTo<string>();
			break;
		case "FilterLookupId4":
			val.FilterLookupId4 = propValue.ConvertTo<string>();
			break;
		case "FilterLookupId5":
			val.FilterLookupId5 = propValue.ConvertTo<string>();
			break;
		case "FilterLookupId6":
			val.FilterLookupId6 = propValue.ConvertTo<string>();
			break;
		case "FilterLookupId7":
			val.FilterLookupId7 = propValue.ConvertTo<string>();
			break;
		case "FilterLookupId8":
			val.FilterLookupId8 = propValue.ConvertTo<string>();
			break;
		case "FilterLookupId9":
			val.FilterLookupId9 = propValue.ConvertTo<string>();
			break;
		case "FilterOp":
			val.FilterOp = propValue.ConvertTo<string>();
			break;
		case "FilterOp1":
			val.FilterOp1 = propValue.ConvertTo<string>();
			break;
		case "FilterOp10":
			val.FilterOp10 = propValue.ConvertTo<string>();
			break;
		case "FilterOp2":
			val.FilterOp2 = propValue.ConvertTo<string>();
			break;
		case "FilterOp3":
			val.FilterOp3 = propValue.ConvertTo<string>();
			break;
		case "FilterOp4":
			val.FilterOp4 = propValue.ConvertTo<string>();
			break;
		case "FilterOp5":
			val.FilterOp5 = propValue.ConvertTo<string>();
			break;
		case "FilterOp6":
			val.FilterOp6 = propValue.ConvertTo<string>();
			break;
		case "FilterOp7":
			val.FilterOp7 = propValue.ConvertTo<string>();
			break;
		case "FilterOp8":
			val.FilterOp8 = propValue.ConvertTo<string>();
			break;
		case "FilterOp9":
			val.FilterOp9 = propValue.ConvertTo<string>();
			break;
		case "FilterValue":
			val.FilterValue = propValue.ConvertTo<string>();
			break;
		case "FilterValue1":
			val.FilterValue1 = propValue.ConvertTo<string>();
			break;
		case "FilterValue10":
			val.FilterValue10 = propValue.ConvertTo<string>();
			break;
		case "FilterValue2":
			val.FilterValue2 = propValue.ConvertTo<string>();
			break;
		case "FilterValue3":
			val.FilterValue3 = propValue.ConvertTo<string>();
			break;
		case "FilterValue4":
			val.FilterValue4 = propValue.ConvertTo<string>();
			break;
		case "FilterValue5":
			val.FilterValue5 = propValue.ConvertTo<string>();
			break;
		case "FilterValue6":
			val.FilterValue6 = propValue.ConvertTo<string>();
			break;
		case "FilterValue7":
			val.FilterValue7 = propValue.ConvertTo<string>();
			break;
		case "FilterValue8":
			val.FilterValue8 = propValue.ConvertTo<string>();
			break;
		case "FilterValue9":
			val.FilterValue9 = propValue.ConvertTo<string>();
			break;
		case "FilterValues":
			val.FilterValues = propValue.ConvertTo<string>();
			break;
		case "FilterValues1":
			val.FilterValues1 = propValue.ConvertTo<string>();
			break;
		case "FilterValues10":
			val.FilterValues10 = propValue.ConvertTo<string>();
			break;
		case "FilterValues2":
			val.FilterValues2 = propValue.ConvertTo<string>();
			break;
		case "FilterValues3":
			val.FilterValues3 = propValue.ConvertTo<string>();
			break;
		case "FilterValues4":
			val.FilterValues4 = propValue.ConvertTo<string>();
			break;
		case "FilterValues5":
			val.FilterValues5 = propValue.ConvertTo<string>();
			break;
		case "FilterValues6":
			val.FilterValues6 = propValue.ConvertTo<string>();
			break;
		case "FilterValues7":
			val.FilterValues7 = propValue.ConvertTo<string>();
			break;
		case "FilterValues8":
			val.FilterValues8 = propValue.ConvertTo<string>();
			break;
		case "FilterValues9":
			val.FilterValues9 = propValue.ConvertTo<string>();
			break;
		case "GroupString":
			val.GroupString = propValue.ConvertTo<string>();
			break;
		case "HasOverrideSelectCommand":
			val.HasOverrideSelectCommand = propValue.ConvertTo<string>();
			break;
		case "ID":
			val.ID = propValue.ConvertTo<string>();
			break;
		case "InplaceFullListSearch":
			val.InplaceFullListSearch = propValue.ConvertTo<string>();
			break;
		case "InplaceSearchQuery":
			val.InplaceSearchQuery = propValue.ConvertTo<string>();
			break;
		case "IsCSR":
			val.IsCSR = propValue.ConvertTo<string>();
			break;
		case "IsGroupRender":
			val.IsGroupRender = propValue.ConvertTo<string>();
			break;
		case "IsXslView":
			val.IsXslView = propValue.ConvertTo<string>();
			break;
		case "ListViewPageUrl":
			val.ListViewPageUrl = propValue.ConvertTo<string>();
			break;
		case "OverrideScope":
			val.OverrideScope = propValue.ConvertTo<string>();
			break;
		case "OverrideSelectCommand":
			val.OverrideSelectCommand = propValue.ConvertTo<string>();
			break;
		case "PageFirstRow":
			val.PageFirstRow = propValue.ConvertTo<string>();
			break;
		case "PageLastRow":
			val.PageLastRow = propValue.ConvertTo<string>();
			break;
		case "RootFolder":
			val.RootFolder = propValue.ConvertTo<string>();
			break;
		case "SortDir":
			val.SortDir = propValue.ConvertTo<string>();
			break;
		case "SortDir1":
			val.SortDir1 = propValue.ConvertTo<string>();
			break;
		case "SortDir10":
			val.SortDir10 = propValue.ConvertTo<string>();
			break;
		case "SortDir2":
			val.SortDir2 = propValue.ConvertTo<string>();
			break;
		case "SortDir3":
			val.SortDir3 = propValue.ConvertTo<string>();
			break;
		case "SortDir4":
			val.SortDir4 = propValue.ConvertTo<string>();
			break;
		case "SortDir5":
			val.SortDir5 = propValue.ConvertTo<string>();
			break;
		case "SortDir6":
			val.SortDir6 = propValue.ConvertTo<string>();
			break;
		case "SortDir7":
			val.SortDir7 = propValue.ConvertTo<string>();
			break;
		case "SortDir8":
			val.SortDir8 = propValue.ConvertTo<string>();
			break;
		case "SortDir9":
			val.SortDir9 = propValue.ConvertTo<string>();
			break;
		case "SortField":
			val.SortField = propValue.ConvertTo<string>();
			break;
		case "SortField1":
			val.SortField1 = propValue.ConvertTo<string>();
			break;
		case "SortField10":
			val.SortField10 = propValue.ConvertTo<string>();
			break;
		case "SortField2":
			val.SortField2 = propValue.ConvertTo<string>();
			break;
		case "SortField3":
			val.SortField3 = propValue.ConvertTo<string>();
			break;
		case "SortField4":
			val.SortField4 = propValue.ConvertTo<string>();
			break;
		case "SortField5":
			val.SortField5 = propValue.ConvertTo<string>();
			break;
		case "SortField6":
			val.SortField6 = propValue.ConvertTo<string>();
			break;
		case "SortField7":
			val.SortField7 = propValue.ConvertTo<string>();
			break;
		case "SortField8":
			val.SortField8 = propValue.ConvertTo<string>();
			break;
		case "SortField9":
			val.SortField9 = propValue.ConvertTo<string>();
			break;
		case "SortFields":
			val.SortFields = propValue.ConvertTo<string>();
			break;
		case "SortFieldValues":
			val.SortFieldValues = propValue.ConvertTo<string>();
			break;
		case "View":
			val.View = propValue.ConvertTo<string>();
			break;
		case "ViewCount":
			val.ViewCount = propValue.ConvertTo<string>();
			break;
		case "ViewId":
			val.ViewId = propValue.ConvertTo<string>();
			break;
		case "ViewPath":
			val.ViewPath = propValue.ConvertTo<string>();
			break;
		case "WebPartId":
			val.WebPartId = propValue.ConvertTo<string>();
			break;
		default:
			base.SetProperty(target, propName, propValue, proxyContext);
			break;
		}
	}

	protected override void WritePropertiesAsJson(JsonWriter writer, object target, ProxyContext proxyContext)
	{
		SPRenderListDataOverrideParameters val = (SPRenderListDataOverrideParameters)((target is SPRenderListDataOverrideParameters) ? target : null);
		if (val != null)
		{
			base.WritePropertiesAsJson(writer, target, proxyContext);
			writer.WriteName("CascDelWarnMessage");
			DataConverter.WriteString(writer, val.CascDelWarnMessage, proxyContext);
			writer.WriteName("CustomAction");
			DataConverter.WriteString(writer, val.CustomAction, proxyContext);
			writer.WriteName("DrillDown");
			DataConverter.WriteString(writer, val.DrillDown, proxyContext);
			writer.WriteName("Field");
			DataConverter.WriteString(writer, val.Field, proxyContext);
			writer.WriteName("FieldInternalName");
			DataConverter.WriteString(writer, val.FieldInternalName, proxyContext);
			writer.WriteName("Filter");
			DataConverter.WriteString(writer, val.Filter, proxyContext);
			writer.WriteName("FilterData");
			DataConverter.WriteString(writer, val.FilterData, proxyContext);
			writer.WriteName("FilterData1");
			DataConverter.WriteString(writer, val.FilterData1, proxyContext);
			writer.WriteName("FilterData10");
			DataConverter.WriteString(writer, val.FilterData10, proxyContext);
			writer.WriteName("FilterData2");
			DataConverter.WriteString(writer, val.FilterData2, proxyContext);
			writer.WriteName("FilterData3");
			DataConverter.WriteString(writer, val.FilterData3, proxyContext);
			writer.WriteName("FilterData4");
			DataConverter.WriteString(writer, val.FilterData4, proxyContext);
			writer.WriteName("FilterData5");
			DataConverter.WriteString(writer, val.FilterData5, proxyContext);
			writer.WriteName("FilterData6");
			DataConverter.WriteString(writer, val.FilterData6, proxyContext);
			writer.WriteName("FilterData7");
			DataConverter.WriteString(writer, val.FilterData7, proxyContext);
			writer.WriteName("FilterData8");
			DataConverter.WriteString(writer, val.FilterData8, proxyContext);
			writer.WriteName("FilterData9");
			DataConverter.WriteString(writer, val.FilterData9, proxyContext);
			writer.WriteName("FilterField");
			DataConverter.WriteString(writer, val.FilterField, proxyContext);
			writer.WriteName("FilterField1");
			DataConverter.WriteString(writer, val.FilterField1, proxyContext);
			writer.WriteName("FilterField10");
			DataConverter.WriteString(writer, val.FilterField10, proxyContext);
			writer.WriteName("FilterField2");
			DataConverter.WriteString(writer, val.FilterField2, proxyContext);
			writer.WriteName("FilterField3");
			DataConverter.WriteString(writer, val.FilterField3, proxyContext);
			writer.WriteName("FilterField4");
			DataConverter.WriteString(writer, val.FilterField4, proxyContext);
			writer.WriteName("FilterField5");
			DataConverter.WriteString(writer, val.FilterField5, proxyContext);
			writer.WriteName("FilterField6");
			DataConverter.WriteString(writer, val.FilterField6, proxyContext);
			writer.WriteName("FilterField7");
			DataConverter.WriteString(writer, val.FilterField7, proxyContext);
			writer.WriteName("FilterField8");
			DataConverter.WriteString(writer, val.FilterField8, proxyContext);
			writer.WriteName("FilterField9");
			DataConverter.WriteString(writer, val.FilterField9, proxyContext);
			writer.WriteName("FilterFields");
			DataConverter.WriteString(writer, val.FilterFields, proxyContext);
			writer.WriteName("FilterFields1");
			DataConverter.WriteString(writer, val.FilterFields1, proxyContext);
			writer.WriteName("FilterFields10");
			DataConverter.WriteString(writer, val.FilterFields10, proxyContext);
			writer.WriteName("FilterFields2");
			DataConverter.WriteString(writer, val.FilterFields2, proxyContext);
			writer.WriteName("FilterFields3");
			DataConverter.WriteString(writer, val.FilterFields3, proxyContext);
			writer.WriteName("FilterFields4");
			DataConverter.WriteString(writer, val.FilterFields4, proxyContext);
			writer.WriteName("FilterFields5");
			DataConverter.WriteString(writer, val.FilterFields5, proxyContext);
			writer.WriteName("FilterFields6");
			DataConverter.WriteString(writer, val.FilterFields6, proxyContext);
			writer.WriteName("FilterFields7");
			DataConverter.WriteString(writer, val.FilterFields7, proxyContext);
			writer.WriteName("FilterFields8");
			DataConverter.WriteString(writer, val.FilterFields8, proxyContext);
			writer.WriteName("FilterFields9");
			DataConverter.WriteString(writer, val.FilterFields9, proxyContext);
			writer.WriteName("FilterLookupId");
			DataConverter.WriteString(writer, val.FilterLookupId, proxyContext);
			writer.WriteName("FilterLookupId1");
			DataConverter.WriteString(writer, val.FilterLookupId1, proxyContext);
			writer.WriteName("FilterLookupId10");
			DataConverter.WriteString(writer, val.FilterLookupId10, proxyContext);
			writer.WriteName("FilterLookupId2");
			DataConverter.WriteString(writer, val.FilterLookupId2, proxyContext);
			writer.WriteName("FilterLookupId3");
			DataConverter.WriteString(writer, val.FilterLookupId3, proxyContext);
			writer.WriteName("FilterLookupId4");
			DataConverter.WriteString(writer, val.FilterLookupId4, proxyContext);
			writer.WriteName("FilterLookupId5");
			DataConverter.WriteString(writer, val.FilterLookupId5, proxyContext);
			writer.WriteName("FilterLookupId6");
			DataConverter.WriteString(writer, val.FilterLookupId6, proxyContext);
			writer.WriteName("FilterLookupId7");
			DataConverter.WriteString(writer, val.FilterLookupId7, proxyContext);
			writer.WriteName("FilterLookupId8");
			DataConverter.WriteString(writer, val.FilterLookupId8, proxyContext);
			writer.WriteName("FilterLookupId9");
			DataConverter.WriteString(writer, val.FilterLookupId9, proxyContext);
			writer.WriteName("FilterOp");
			DataConverter.WriteString(writer, val.FilterOp, proxyContext);
			writer.WriteName("FilterOp1");
			DataConverter.WriteString(writer, val.FilterOp1, proxyContext);
			writer.WriteName("FilterOp10");
			DataConverter.WriteString(writer, val.FilterOp10, proxyContext);
			writer.WriteName("FilterOp2");
			DataConverter.WriteString(writer, val.FilterOp2, proxyContext);
			writer.WriteName("FilterOp3");
			DataConverter.WriteString(writer, val.FilterOp3, proxyContext);
			writer.WriteName("FilterOp4");
			DataConverter.WriteString(writer, val.FilterOp4, proxyContext);
			writer.WriteName("FilterOp5");
			DataConverter.WriteString(writer, val.FilterOp5, proxyContext);
			writer.WriteName("FilterOp6");
			DataConverter.WriteString(writer, val.FilterOp6, proxyContext);
			writer.WriteName("FilterOp7");
			DataConverter.WriteString(writer, val.FilterOp7, proxyContext);
			writer.WriteName("FilterOp8");
			DataConverter.WriteString(writer, val.FilterOp8, proxyContext);
			writer.WriteName("FilterOp9");
			DataConverter.WriteString(writer, val.FilterOp9, proxyContext);
			writer.WriteName("FilterValue");
			DataConverter.WriteString(writer, val.FilterValue, proxyContext);
			writer.WriteName("FilterValue1");
			DataConverter.WriteString(writer, val.FilterValue1, proxyContext);
			writer.WriteName("FilterValue10");
			DataConverter.WriteString(writer, val.FilterValue10, proxyContext);
			writer.WriteName("FilterValue2");
			DataConverter.WriteString(writer, val.FilterValue2, proxyContext);
			writer.WriteName("FilterValue3");
			DataConverter.WriteString(writer, val.FilterValue3, proxyContext);
			writer.WriteName("FilterValue4");
			DataConverter.WriteString(writer, val.FilterValue4, proxyContext);
			writer.WriteName("FilterValue5");
			DataConverter.WriteString(writer, val.FilterValue5, proxyContext);
			writer.WriteName("FilterValue6");
			DataConverter.WriteString(writer, val.FilterValue6, proxyContext);
			writer.WriteName("FilterValue7");
			DataConverter.WriteString(writer, val.FilterValue7, proxyContext);
			writer.WriteName("FilterValue8");
			DataConverter.WriteString(writer, val.FilterValue8, proxyContext);
			writer.WriteName("FilterValue9");
			DataConverter.WriteString(writer, val.FilterValue9, proxyContext);
			writer.WriteName("FilterValues");
			DataConverter.WriteString(writer, val.FilterValues, proxyContext);
			writer.WriteName("FilterValues1");
			DataConverter.WriteString(writer, val.FilterValues1, proxyContext);
			writer.WriteName("FilterValues10");
			DataConverter.WriteString(writer, val.FilterValues10, proxyContext);
			writer.WriteName("FilterValues2");
			DataConverter.WriteString(writer, val.FilterValues2, proxyContext);
			writer.WriteName("FilterValues3");
			DataConverter.WriteString(writer, val.FilterValues3, proxyContext);
			writer.WriteName("FilterValues4");
			DataConverter.WriteString(writer, val.FilterValues4, proxyContext);
			writer.WriteName("FilterValues5");
			DataConverter.WriteString(writer, val.FilterValues5, proxyContext);
			writer.WriteName("FilterValues6");
			DataConverter.WriteString(writer, val.FilterValues6, proxyContext);
			writer.WriteName("FilterValues7");
			DataConverter.WriteString(writer, val.FilterValues7, proxyContext);
			writer.WriteName("FilterValues8");
			DataConverter.WriteString(writer, val.FilterValues8, proxyContext);
			writer.WriteName("FilterValues9");
			DataConverter.WriteString(writer, val.FilterValues9, proxyContext);
			writer.WriteName("GroupString");
			DataConverter.WriteString(writer, val.GroupString, proxyContext);
			writer.WriteName("HasOverrideSelectCommand");
			DataConverter.WriteString(writer, val.HasOverrideSelectCommand, proxyContext);
			writer.WriteName("ID");
			DataConverter.WriteString(writer, val.ID, proxyContext);
			writer.WriteName("InplaceFullListSearch");
			DataConverter.WriteString(writer, val.InplaceFullListSearch, proxyContext);
			writer.WriteName("InplaceSearchQuery");
			DataConverter.WriteString(writer, val.InplaceSearchQuery, proxyContext);
			writer.WriteName("IsCSR");
			DataConverter.WriteString(writer, val.IsCSR, proxyContext);
			writer.WriteName("IsGroupRender");
			DataConverter.WriteString(writer, val.IsGroupRender, proxyContext);
			writer.WriteName("IsXslView");
			DataConverter.WriteString(writer, val.IsXslView, proxyContext);
			writer.WriteName("ListViewPageUrl");
			DataConverter.WriteString(writer, val.ListViewPageUrl, proxyContext);
			writer.WriteName("OverrideScope");
			DataConverter.WriteString(writer, val.OverrideScope, proxyContext);
			writer.WriteName("OverrideSelectCommand");
			DataConverter.WriteString(writer, val.OverrideSelectCommand, proxyContext);
			writer.WriteName("PageFirstRow");
			DataConverter.WriteString(writer, val.PageFirstRow, proxyContext);
			writer.WriteName("PageLastRow");
			DataConverter.WriteString(writer, val.PageLastRow, proxyContext);
			writer.WriteName("RootFolder");
			DataConverter.WriteString(writer, val.RootFolder, proxyContext);
			writer.WriteName("SortDir");
			DataConverter.WriteString(writer, val.SortDir, proxyContext);
			writer.WriteName("SortDir1");
			DataConverter.WriteString(writer, val.SortDir1, proxyContext);
			writer.WriteName("SortDir10");
			DataConverter.WriteString(writer, val.SortDir10, proxyContext);
			writer.WriteName("SortDir2");
			DataConverter.WriteString(writer, val.SortDir2, proxyContext);
			writer.WriteName("SortDir3");
			DataConverter.WriteString(writer, val.SortDir3, proxyContext);
			writer.WriteName("SortDir4");
			DataConverter.WriteString(writer, val.SortDir4, proxyContext);
			writer.WriteName("SortDir5");
			DataConverter.WriteString(writer, val.SortDir5, proxyContext);
			writer.WriteName("SortDir6");
			DataConverter.WriteString(writer, val.SortDir6, proxyContext);
			writer.WriteName("SortDir7");
			DataConverter.WriteString(writer, val.SortDir7, proxyContext);
			writer.WriteName("SortDir8");
			DataConverter.WriteString(writer, val.SortDir8, proxyContext);
			writer.WriteName("SortDir9");
			DataConverter.WriteString(writer, val.SortDir9, proxyContext);
			writer.WriteName("SortField");
			DataConverter.WriteString(writer, val.SortField, proxyContext);
			writer.WriteName("SortField1");
			DataConverter.WriteString(writer, val.SortField1, proxyContext);
			writer.WriteName("SortField10");
			DataConverter.WriteString(writer, val.SortField10, proxyContext);
			writer.WriteName("SortField2");
			DataConverter.WriteString(writer, val.SortField2, proxyContext);
			writer.WriteName("SortField3");
			DataConverter.WriteString(writer, val.SortField3, proxyContext);
			writer.WriteName("SortField4");
			DataConverter.WriteString(writer, val.SortField4, proxyContext);
			writer.WriteName("SortField5");
			DataConverter.WriteString(writer, val.SortField5, proxyContext);
			writer.WriteName("SortField6");
			DataConverter.WriteString(writer, val.SortField6, proxyContext);
			writer.WriteName("SortField7");
			DataConverter.WriteString(writer, val.SortField7, proxyContext);
			writer.WriteName("SortField8");
			DataConverter.WriteString(writer, val.SortField8, proxyContext);
			writer.WriteName("SortField9");
			DataConverter.WriteString(writer, val.SortField9, proxyContext);
			writer.WriteName("SortFields");
			DataConverter.WriteString(writer, val.SortFields, proxyContext);
			writer.WriteName("SortFieldValues");
			DataConverter.WriteString(writer, val.SortFieldValues, proxyContext);
			writer.WriteName("View");
			DataConverter.WriteString(writer, val.View, proxyContext);
			writer.WriteName("ViewCount");
			DataConverter.WriteString(writer, val.ViewCount, proxyContext);
			writer.WriteName("ViewId");
			DataConverter.WriteString(writer, val.ViewId, proxyContext);
			writer.WriteName("ViewPath");
			DataConverter.WriteString(writer, val.ViewPath, proxyContext);
			writer.WriteName("WebPartId");
			DataConverter.WriteString(writer, val.WebPartId, proxyContext);
		}
	}

	protected override IEnumerable<PropertyInformation> GetProperties(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		foreach (PropertyInformation property in base.GetProperties(proxyContext))
		{
			yield return property;
		}
		yield return new PropertyInformation
		{
			Name = "CascDelWarnMessage",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CascDelWarnMessage",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "CustomAction",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "CustomAction",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "DrillDown",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "DrillDown",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "Field",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Field",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FieldInternalName",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FieldInternalName",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "Filter",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "Filter",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterData",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterData",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterData1",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterData1",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterData10",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterData10",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterData2",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterData2",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterData3",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterData3",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterData4",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterData4",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterData5",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterData5",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterData6",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterData6",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterData7",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterData7",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterData8",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterData8",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterData9",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterData9",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterField",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterField",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterField1",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterField1",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterField10",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterField10",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterField2",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterField2",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterField3",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterField3",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterField4",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterField4",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterField5",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterField5",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterField6",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterField6",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterField7",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterField7",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterField8",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterField8",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterField9",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterField9",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterFields",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterFields",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterFields1",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterFields1",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterFields10",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterFields10",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterFields2",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterFields2",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterFields3",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterFields3",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterFields4",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterFields4",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterFields5",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterFields5",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterFields6",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterFields6",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterFields7",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterFields7",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterFields8",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterFields8",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterFields9",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterFields9",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterLookupId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterLookupId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterLookupId1",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterLookupId1",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterLookupId10",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterLookupId10",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterLookupId2",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterLookupId2",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterLookupId3",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterLookupId3",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterLookupId4",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterLookupId4",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterLookupId5",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterLookupId5",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterLookupId6",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterLookupId6",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterLookupId7",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterLookupId7",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterLookupId8",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterLookupId8",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterLookupId9",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterLookupId9",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterOp",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterOp",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterOp1",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterOp1",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterOp10",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterOp10",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterOp2",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterOp2",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterOp3",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterOp3",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterOp4",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterOp4",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterOp5",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterOp5",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterOp6",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterOp6",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterOp7",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterOp7",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterOp8",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterOp8",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterOp9",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterOp9",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterValue",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterValue",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterValue1",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterValue1",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterValue10",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterValue10",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterValue2",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterValue2",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterValue3",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterValue3",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterValue4",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterValue4",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterValue5",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterValue5",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterValue6",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterValue6",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterValue7",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterValue7",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterValue8",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterValue8",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterValue9",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterValue9",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterValues",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterValues",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterValues1",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterValues1",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterValues10",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterValues10",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterValues2",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterValues2",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterValues3",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterValues3",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterValues4",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterValues4",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterValues5",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterValues5",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterValues6",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterValues6",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterValues7",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterValues7",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterValues8",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterValues8",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "FilterValues9",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "FilterValues9",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "GroupString",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "GroupString",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "HasOverrideSelectCommand",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "HasOverrideSelectCommand",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "ID",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ID",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "InplaceFullListSearch",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "InplaceFullListSearch",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "InplaceSearchQuery",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "InplaceSearchQuery",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "IsCSR",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "IsCSR",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "IsGroupRender",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "IsGroupRender",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "IsXslView",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "IsXslView",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "ListViewPageUrl",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ListViewPageUrl",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "OverrideScope",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "OverrideScope",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "OverrideSelectCommand",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "OverrideSelectCommand",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "PageFirstRow",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PageFirstRow",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "PageLastRow",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "PageLastRow",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "RootFolder",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "RootFolder",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "SortDir",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SortDir",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "SortDir1",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SortDir1",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "SortDir10",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SortDir10",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "SortDir2",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SortDir2",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "SortDir3",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SortDir3",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "SortDir4",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SortDir4",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "SortDir5",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SortDir5",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "SortDir6",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SortDir6",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "SortDir7",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SortDir7",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "SortDir8",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SortDir8",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "SortDir9",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SortDir9",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "SortField",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SortField",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "SortField1",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SortField1",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "SortField10",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SortField10",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "SortField2",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SortField2",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "SortField3",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SortField3",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "SortField4",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SortField4",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "SortField5",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SortField5",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "SortField6",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SortField6",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "SortField7",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SortField7",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "SortField8",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SortField8",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "SortField9",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SortField9",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "SortFields",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SortFields",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "SortFieldValues",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "SortFieldValues",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "View",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "View",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "ViewCount",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ViewCount",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "ViewId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ViewId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "ViewPath",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "ViewPath",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
		yield return new PropertyInformation
		{
			Name = "WebPartId",
			IsStatic = false,
			PropertyODataType = ODataType.Primitive,
			ExcludeFromDefaultRetrieval = false,
			PropertyType = typeof(string),
			ReadOnly = false,
			RequiredForHttpPutRequest = true,
			DefaultValue = null,
			OriginalName = "WebPartId",
			RESTfulPropertyType = null,
			RequiredRight = ResourceRight.Default,
			IsBeta = false,
			RESTfulUseRawQueryStringValue = true
		};
	}
}
