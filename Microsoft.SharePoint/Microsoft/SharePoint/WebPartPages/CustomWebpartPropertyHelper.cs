using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FEC RID: 12268
	internal class CustomWebpartPropertyHelper
	{
		// Token: 0x0601DB86 RID: 121734 RVA: 0x00A452C3 File Offset: 0x00A434C3
		public CustomWebpartPropertyHelper(WebPart webpart, List<CustomWebPartProperty> props, bool bClientRender)
		{
			this._wp = webpart;
			this._customWebPartProps = props;
			this._bClientRender = bClientRender;
		}

		// Token: 0x0601DB87 RID: 121735 RVA: 0x00A452E0 File Offset: 0x00A434E0
		public List<SPEditorPartProperty> GetToolPaneCustomProperties(bool excludeSharedProperties)
		{
			if (excludeSharedProperties && SPUtility.ContextCompatibilityLevel < 15)
			{
				return null;
			}
			List<SPEditorPartProperty> list = new List<SPEditorPartProperty>();
			foreach (CustomWebPartProperty customWebPartProperty in this._customWebPartProps)
			{
				if ((!customWebPartProperty.IsCSROnly || this._bClientRender) && (!customWebPartProperty.V14Hidden || SPUtility.IsCompatibilityLevel15Up))
				{
					string text = WebPartPageResource.GetString(customWebPartProperty.PropertyName);
					if (string.IsNullOrEmpty(text))
					{
						text = WebPartPageResource.GetString(customWebPartProperty.PropertyName + "Literal");
					}
					SPEditorPartProperty speditorPartProperty;
					if (customWebPartProperty.propertyType == SPClientWebPartElement.ClientWebPartPropertyType.Boolean)
					{
						speditorPartProperty = new SPEditorPartBoolProperty(customWebPartProperty.PropertyName, text, customWebPartProperty.RequiresDesignerPermission);
					}
					else if (customWebPartProperty.propertyType == SPClientWebPartElement.ClientWebPartPropertyType.Enum)
					{
						List<SPEditorPartChoicePropertyItem> list2 = new List<SPEditorPartChoicePropertyItem>();
						int num = 0;
						string[] array = customWebPartProperty.customEnum.resourceStrings;
						if (array != null && array.Length != Enum.GetNames(customWebPartProperty.customEnum.enumType).Length)
						{
							array = null;
							ULS.SendTraceTag(2171168U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", new object[] { "Resource strings size mismatch for webpart ToolPane custom enum: " + customWebPartProperty.customEnum.ToString() });
						}
						foreach (object obj in Enum.GetValues(customWebPartProperty.customEnum.enumType))
						{
							string text2 = Enum.GetName(customWebPartProperty.customEnum.enumType, obj);
							if (array != null)
							{
								text2 = WebPartPageResource.GetString(array[num++], new object[] { text2 });
							}
							list2.Add(new SPEditorPartChoicePropertyItem(text2, obj.ToString()));
						}
						speditorPartProperty = new SPEditorPartChoiceProperty(customWebPartProperty.PropertyName, text, customWebPartProperty.RequiresDesignerPermission, list2.ToArray());
					}
					else
					{
						speditorPartProperty = new SPEditorPartStringProperty(customWebPartProperty.PropertyName, text, customWebPartProperty.RequiresDesignerPermission);
					}
					speditorPartProperty.Description = WebPartPageResource.GetString(customWebPartProperty.PropertyDescription);
					speditorPartProperty.Category = WebPartPageResource.GetString(customWebPartProperty.Catetory);
					speditorPartProperty.SyncChanges += this.ToolPane_OnSyncChanges;
					speditorPartProperty.ApplyChanges += this.ToolPane_OnApply;
					list.Add(speditorPartProperty);
				}
			}
			return list;
		}

		// Token: 0x0601DB88 RID: 121736 RVA: 0x00A4556C File Offset: 0x00A4376C
		private void ToolPane_OnSyncChanges(SPEditorPartProperty psp, SPEditorPartPropertySyncChangesEventArgs syncData)
		{
			foreach (CustomWebPartProperty customWebPartProperty in this._customWebPartProps)
			{
				if (psp.Name == customWebPartProperty.PropertyName)
				{
					Type type = this._wp.GetType();
					object obj = type.InvokeMember(customWebPartProperty.PropertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty, null, this._wp, null);
					if (customWebPartProperty.propertyType == SPClientWebPartElement.ClientWebPartPropertyType.Boolean)
					{
						syncData.Value = (bool)obj;
						break;
					}
					if (customWebPartProperty.propertyType == SPClientWebPartElement.ClientWebPartPropertyType.Enum)
					{
						syncData.Value = Enum.Parse(customWebPartProperty.customEnum.enumType, obj.ToString());
						break;
					}
					syncData.Value = ((obj == null) ? string.Empty : obj.ToString());
					break;
				}
			}
			syncData.Enabled = true;
		}

		// Token: 0x0601DB89 RID: 121737 RVA: 0x00A4565C File Offset: 0x00A4385C
		private bool ToolPane_OnApply(SPEditorPartProperty partProperty, SPEditorPartPropertyApplyChangesEventArgs eventArgs)
		{
			foreach (CustomWebPartProperty customWebPartProperty in this._customWebPartProps)
			{
				if (partProperty.Name == customWebPartProperty.PropertyName)
				{
					object obj = eventArgs.Value;
					if (customWebPartProperty.propertyType == SPClientWebPartElement.ClientWebPartPropertyType.Enum)
					{
						obj = Enum.ToObject(customWebPartProperty.customEnum.enumType, obj);
					}
					Type type = this._wp.GetType();
					type.InvokeMember(customWebPartProperty.PropertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.SetProperty, null, this._wp, new object[] { obj }, CultureInfo.InvariantCulture);
					break;
				}
			}
			return true;
		}

		// Token: 0x04018EA3 RID: 102051
		private WebPart _wp;

		// Token: 0x04018EA4 RID: 102052
		private bool _bClientRender;

		// Token: 0x04018EA5 RID: 102053
		private List<CustomWebPartProperty> _customWebPartProps;
	}
}
