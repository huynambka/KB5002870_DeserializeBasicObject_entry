using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x020037A0 RID: 14240
	internal static class ODataWriterEx
	{
		// Token: 0x06020FAB RID: 135083 RVA: 0x00B6D2F6 File Offset: 0x00B6B4F6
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
			ODataWriterEx.WriteODataItemEx(odataWriter, entryEx);
			odataWriter.Flush();
		}

		// Token: 0x06020FAC RID: 135084 RVA: 0x00B6D324 File Offset: 0x00B6B524
		internal static ODataEntryEx GetODataEntryEx(IEnumerable<ParameterInputValue> inputValues)
		{
			if (inputValues == null)
			{
				throw new ArgumentNullException("inputValues");
			}
			ODataEntryEx odataEntryEx = new ODataEntryEx(new ODataEntry());
			List<ODataProperty> list = new List<ODataProperty>();
			foreach (ParameterInputValue parameterInputValue in inputValues)
			{
				if (parameterInputValue.Value != null)
				{
					IParameter parameter = parameterInputValue.Parameter;
					ITypeDescriptor rootTypeDescriptor = parameter.GetRootTypeDescriptor();
					string odataEntityType = ODataMethodPropertyParser.GetODataEntityType(rootTypeDescriptor);
					if (string.IsNullOrWhiteSpace(odataEntityType))
					{
						list.Add(ODataWriterEx.GetODataEntryPropery(parameter, rootTypeDescriptor, parameterInputValue.Value));
					}
					else
					{
						string odataItemNavigationLink = ODataMethodPropertyParser.GetODataItemNavigationLink(rootTypeDescriptor, true);
						odataEntryEx.AddChildItem(ODataWriterEx.GetODataItemEx(parameter, rootTypeDescriptor, parameterInputValue.Value, 1, odataItemNavigationLink));
					}
				}
			}
			odataEntryEx.Entry.Properties = list;
			return odataEntryEx;
		}

		// Token: 0x06020FAD RID: 135085 RVA: 0x00B6D3F8 File Offset: 0x00B6B5F8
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
			foreach (ODataItemEx odataItemEx in itemEx.ChildItems)
			{
				ODataWriterEx.WriteODataItemEx(writer, odataItemEx);
			}
			writer.WriteEnd();
			if (itemEx.NavigationLink != null)
			{
				writer.WriteEnd();
			}
		}

		// Token: 0x06020FAE RID: 135086 RVA: 0x00B6D4AC File Offset: 0x00B6B6AC
		private static ODataItemEx GetODataItemEx(IParameter parameter, ITypeDescriptor paramTypeDescr, object value, int expansionDepth, string navigationLinkName = null)
		{
			if (expansionDepth > 1)
			{
				throw new RuntimeException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ODataSystemUtility_RequestUnsupportedDepth"), new object[] { 2 }));
			}
			ODataItemEx odataItemEx = null;
			Type dotNetType = parameter.TypeReflector.GetDotNetType(paramTypeDescr);
			if (dotNetType.IsAssignableFrom(typeof(DynamicType[])))
			{
				odataItemEx = new ODataFeedEx(new ODataFeed
				{
					Id = "Feed"
				});
				if (!string.IsNullOrEmpty(navigationLinkName))
				{
					odataItemEx.NavigationLink = new ODataNavigationLink
					{
						IsCollection = new bool?(true),
						Name = navigationLinkName,
						Url = new Uri("urn:")
					};
				}
				DynamicType[] array = (DynamicType[])value;
				foreach (DynamicType dynamicType in array)
				{
					odataItemEx.AddChildItem(ODataWriterEx.GetODataItemEx(parameter, paramTypeDescr.GetChildTypeDescriptors()[0], dynamicType, expansionDepth, null));
				}
			}
			else
			{
				if (!dotNetType.IsAssignableFrom(typeof(DynamicType)))
				{
					throw new InvalidOperationException("OData only supports arry of DynamicType or DynamicType object for OData feeds or entries.");
				}
				odataItemEx = new ODataEntryEx(new ODataEntry
				{
					Id = "Entry"
				});
				if (!string.IsNullOrEmpty(navigationLinkName))
				{
					odataItemEx.NavigationLink = new ODataNavigationLink
					{
						IsCollection = new bool?(false),
						Name = navigationLinkName,
						Url = new Uri("urn:")
					};
				}
				List<ODataProperty> list = new List<ODataProperty>();
				DynamicType dynamicType2 = (DynamicType)value;
				ITypeDescriptorCollection childTypeDescriptors = paramTypeDescr.GetChildTypeDescriptors();
				foreach (ITypeDescriptor typeDescriptor in childTypeDescriptors)
				{
					string text = ((!string.IsNullOrEmpty(typeDescriptor.LobName)) ? typeDescriptor.LobName : typeDescriptor.Name);
					if (dynamicType2.ContainsKey(text) && dynamicType2[typeDescriptor.Name] != null)
					{
						string odataEntityType = ODataMethodPropertyParser.GetODataEntityType(typeDescriptor);
						if (string.IsNullOrEmpty(odataEntityType))
						{
							list.Add(ODataWriterEx.GetODataEntryPropery(parameter, typeDescriptor, dynamicType2[typeDescriptor.Name]));
						}
						else
						{
							string odataItemNavigationLink = ODataMethodPropertyParser.GetODataItemNavigationLink(typeDescriptor, true);
							odataItemEx.AddChildItem(ODataWriterEx.GetODataItemEx(parameter, typeDescriptor, dynamicType2[typeDescriptor.Name], expansionDepth + 1, odataItemNavigationLink));
						}
					}
				}
				ODataEntry entry = (odataItemEx as ODataEntryEx).Entry;
				entry.Properties = list;
			}
			return odataItemEx;
		}

		// Token: 0x06020FAF RID: 135087 RVA: 0x00B6D730 File Offset: 0x00B6B930
		private static ODataProperty GetODataEntryPropery(IParameter parameter, ITypeDescriptor paramTypeDescr, object value)
		{
			Type dotNetType = parameter.TypeReflector.GetDotNetType(paramTypeDescr);
			string text = ((!string.IsNullOrEmpty(paramTypeDescr.LobName)) ? paramTypeDescr.LobName : paramTypeDescr.Name);
			if (dotNetType.IsAssignableFrom(typeof(DynamicType[])))
			{
				throw new InvalidOperationException("OData does not support array of complex types in the input.");
			}
			if (dotNetType.IsAssignableFrom(typeof(DynamicType)))
			{
				return new ODataProperty
				{
					Name = text,
					Value = ODataWriterEx.CreateComplexValue(parameter, paramTypeDescr, value as DynamicType)
				};
			}
			return new ODataProperty
			{
				Name = text,
				Value = value
			};
		}

		// Token: 0x06020FB0 RID: 135088 RVA: 0x00B6D7CC File Offset: 0x00B6B9CC
		private static ODataComplexValue CreateComplexValue(IParameter parameter, ITypeDescriptor td, DynamicType inputObject)
		{
			ODataComplexValue odataComplexValue = null;
			ITypeDescriptorCollection childTypeDescriptors = td.GetChildTypeDescriptors();
			List<ODataProperty> list = new List<ODataProperty>();
			foreach (ITypeDescriptor typeDescriptor in childTypeDescriptors)
			{
				string text = ((!string.IsNullOrEmpty(typeDescriptor.LobName)) ? typeDescriptor.LobName : typeDescriptor.Name);
				if (inputObject.ContainsKey(typeDescriptor.Name))
				{
					Type dotNetType = parameter.TypeReflector.GetDotNetType(typeDescriptor);
					if (dotNetType.IsAssignableFrom(typeof(DynamicType[])))
					{
						throw new InvalidOperationException("OData does not support array of complex types in the input.");
					}
					ODataProperty odataProperty;
					if (dotNetType.IsAssignableFrom(typeof(DynamicType)))
					{
						odataProperty = new ODataProperty
						{
							Name = text,
							Value = ODataWriterEx.CreateComplexValue(parameter, typeDescriptor, inputObject[typeDescriptor.Name] as DynamicType)
						};
					}
					else
					{
						odataProperty = new ODataProperty
						{
							Name = text,
							Value = inputObject[typeDescriptor.Name]
						};
					}
					list.Add(odataProperty);
				}
			}
			if (list.Count > 0)
			{
				odataComplexValue = new ODataComplexValue();
				odataComplexValue.Properties = list;
			}
			return odataComplexValue;
		}
	}
}
