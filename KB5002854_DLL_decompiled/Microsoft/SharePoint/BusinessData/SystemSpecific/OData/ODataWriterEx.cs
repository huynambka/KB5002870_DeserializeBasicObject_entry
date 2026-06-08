using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal static class ODataWriterEx
{
	internal static void Write(ODataWriter odataWriter, ODataEntryEx entryEx)
	{
		if (odataWriter == null)
		{
			throw new ArgumentNullException("odataWriter");
		}
		if (entryEx == null)
		{
			throw new ArgumentNullException("entryEx");
		}
		WriteODataItemEx(odataWriter, entryEx);
		odataWriter.Flush();
	}

	internal static ODataEntryEx GetODataEntryEx(IEnumerable<ParameterInputValue> inputValues)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		if (inputValues == null)
		{
			throw new ArgumentNullException("inputValues");
		}
		ODataEntryEx oDataEntryEx = new ODataEntryEx(new ODataEntry());
		List<ODataProperty> list = new List<ODataProperty>();
		foreach (ParameterInputValue inputValue in inputValues)
		{
			if (inputValue.Value != null)
			{
				IParameter parameter = inputValue.Parameter;
				ITypeDescriptor rootTypeDescriptor = parameter.GetRootTypeDescriptor();
				string oDataEntityType = ODataMethodPropertyParser.GetODataEntityType(rootTypeDescriptor);
				if (string.IsNullOrWhiteSpace(oDataEntityType))
				{
					list.Add(GetODataEntryPropery(parameter, rootTypeDescriptor, inputValue.Value));
					continue;
				}
				string oDataItemNavigationLink = ODataMethodPropertyParser.GetODataItemNavigationLink(rootTypeDescriptor, throwIfNotExist: true);
				oDataEntryEx.AddChildItem(GetODataItemEx(parameter, rootTypeDescriptor, inputValue.Value, 1, oDataItemNavigationLink));
			}
		}
		oDataEntryEx.Entry.Properties = list;
		return oDataEntryEx;
	}

	private static void WriteODataItemEx(ODataWriter writer, ODataItemEx itemEx)
	{
		if (itemEx.NavigationLink != null)
		{
			writer.WriteStart(itemEx.NavigationLink);
		}
		switch (itemEx.Kind)
		{
		case PayloadKind.Entry:
			writer.WriteStart((itemEx as ODataEntryEx).Entry);
			break;
		case PayloadKind.Feed:
			writer.WriteStart((itemEx as ODataFeedEx).Feed);
			break;
		}
		foreach (ODataItemEx childItem in itemEx.ChildItems)
		{
			WriteODataItemEx(writer, childItem);
		}
		writer.WriteEnd();
		if (itemEx.NavigationLink != null)
		{
			writer.WriteEnd();
		}
	}

	private static ODataItemEx GetODataItemEx(IParameter parameter, ITypeDescriptor paramTypeDescr, object value, int expansionDepth, string navigationLinkName = null)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected O, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected O, but got Unknown
		if (expansionDepth > 1)
		{
			throw new RuntimeException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ODataSystemUtility_RequestUnsupportedDepth"), new object[1] { 2 }));
		}
		ODataItemEx oDataItemEx = null;
		Type dotNetType = parameter.TypeReflector.GetDotNetType(paramTypeDescr);
		if (dotNetType.IsAssignableFrom(typeof(DynamicType[])))
		{
			ODataFeed val = new ODataFeed();
			val.Id = "Feed";
			oDataItemEx = new ODataFeedEx(val);
			if (!string.IsNullOrEmpty(navigationLinkName))
			{
				ODataItemEx oDataItemEx2 = oDataItemEx;
				ODataNavigationLink val2 = new ODataNavigationLink();
				val2.IsCollection = true;
				val2.Name = navigationLinkName;
				val2.Url = new Uri("urn:");
				oDataItemEx2.NavigationLink = val2;
			}
			DynamicType[] array = (DynamicType[])value;
			DynamicType[] array2 = array;
			foreach (DynamicType value2 in array2)
			{
				oDataItemEx.AddChildItem(GetODataItemEx(parameter, ((IReadOnlyCollection<ITypeDescriptor>)(object)paramTypeDescr.GetChildTypeDescriptors())[0], value2, expansionDepth));
			}
		}
		else
		{
			if (!dotNetType.IsAssignableFrom(typeof(DynamicType)))
			{
				throw new InvalidOperationException("OData only supports arry of DynamicType or DynamicType object for OData feeds or entries.");
			}
			ODataEntry val3 = new ODataEntry();
			val3.Id = "Entry";
			oDataItemEx = new ODataEntryEx(val3);
			if (!string.IsNullOrEmpty(navigationLinkName))
			{
				ODataItemEx oDataItemEx3 = oDataItemEx;
				ODataNavigationLink val4 = new ODataNavigationLink();
				val4.IsCollection = false;
				val4.Name = navigationLinkName;
				val4.Url = new Uri("urn:");
				oDataItemEx3.NavigationLink = val4;
			}
			List<ODataProperty> list = new List<ODataProperty>();
			DynamicType val5 = (DynamicType)value;
			ITypeDescriptorCollection childTypeDescriptors = paramTypeDescr.GetChildTypeDescriptors();
			foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)childTypeDescriptors)
			{
				string text = ((!string.IsNullOrEmpty(item.LobName)) ? item.LobName : ((IMetadataStruct)item).Name);
				if (val5.ContainsKey(text) && val5[((IMetadataStruct)item).Name] != null)
				{
					string oDataEntityType = ODataMethodPropertyParser.GetODataEntityType(item);
					if (string.IsNullOrEmpty(oDataEntityType))
					{
						list.Add(GetODataEntryPropery(parameter, item, val5[((IMetadataStruct)item).Name]));
						continue;
					}
					string oDataItemNavigationLink = ODataMethodPropertyParser.GetODataItemNavigationLink(item, throwIfNotExist: true);
					oDataItemEx.AddChildItem(GetODataItemEx(parameter, item, val5[((IMetadataStruct)item).Name], expansionDepth + 1, oDataItemNavigationLink));
				}
			}
			ODataEntry entry = (oDataItemEx as ODataEntryEx).Entry;
			entry.Properties = list;
		}
		return oDataItemEx;
	}

	private static ODataProperty GetODataEntryPropery(IParameter parameter, ITypeDescriptor paramTypeDescr, object value)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		Type dotNetType = parameter.TypeReflector.GetDotNetType(paramTypeDescr);
		string name = ((!string.IsNullOrEmpty(paramTypeDescr.LobName)) ? paramTypeDescr.LobName : ((IMetadataStruct)paramTypeDescr).Name);
		if (dotNetType.IsAssignableFrom(typeof(DynamicType[])))
		{
			throw new InvalidOperationException("OData does not support array of complex types in the input.");
		}
		if (dotNetType.IsAssignableFrom(typeof(DynamicType)))
		{
			ODataProperty val = new ODataProperty();
			val.Name = name;
			val.Value = CreateComplexValue(parameter, paramTypeDescr, (DynamicType)((value is DynamicType) ? value : null));
			return val;
		}
		ODataProperty val2 = new ODataProperty();
		val2.Name = name;
		val2.Value = value;
		return val2;
	}

	private static ODataComplexValue CreateComplexValue(IParameter parameter, ITypeDescriptor td, DynamicType inputObject)
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected O, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		ODataComplexValue val = null;
		ITypeDescriptorCollection childTypeDescriptors = td.GetChildTypeDescriptors();
		List<ODataProperty> list = new List<ODataProperty>();
		foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)childTypeDescriptors)
		{
			string name = ((!string.IsNullOrEmpty(item.LobName)) ? item.LobName : ((IMetadataStruct)item).Name);
			if (inputObject.ContainsKey(((IMetadataStruct)item).Name))
			{
				Type dotNetType = parameter.TypeReflector.GetDotNetType(item);
				ODataProperty val2 = null;
				if (dotNetType.IsAssignableFrom(typeof(DynamicType[])))
				{
					throw new InvalidOperationException("OData does not support array of complex types in the input.");
				}
				if (dotNetType.IsAssignableFrom(typeof(DynamicType)))
				{
					ODataProperty val3 = new ODataProperty();
					val3.Name = name;
					_003F val4 = val3;
					object obj = inputObject[((IMetadataStruct)item).Name];
					((ODataProperty)val4).Value = CreateComplexValue(parameter, item, (DynamicType)((obj is DynamicType) ? obj : null));
					val2 = val3;
				}
				else
				{
					ODataProperty val5 = new ODataProperty();
					val5.Name = name;
					val5.Value = inputObject[((IMetadataStruct)item).Name];
					val2 = val5;
				}
				list.Add(val2);
			}
		}
		if (list.Count > 0)
		{
			val = new ODataComplexValue();
			val.Properties = list;
		}
		return val;
	}
}
