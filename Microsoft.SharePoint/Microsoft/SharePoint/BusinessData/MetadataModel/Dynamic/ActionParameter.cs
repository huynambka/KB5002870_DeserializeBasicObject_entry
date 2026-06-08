using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic
{
	// Token: 0x02003684 RID: 13956
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class ActionParameter : MetadataObject, IActionParameter, IMetadataObject, IMetadataStruct
	{
		// Token: 0x06020558 RID: 132440 RVA: 0x00B30E34 File Offset: 0x00B2F034
		internal ActionParameter(string name, IDynamicMetadataProvider provider, byte index, Action action)
			: base(name, provider)
		{
			if (action == null)
			{
				throw new ArgumentNullException("action");
			}
			this.action = action;
			this.index = index;
		}

		// Token: 0x06020559 RID: 132441 RVA: 0x00B30E5C File Offset: 0x00B2F05C
		public IAction GetAction()
		{
			return this.action;
		}

		// Token: 0x1700A586 RID: 42374
		// (get) Token: 0x0602055A RID: 132442 RVA: 0x00B30E64 File Offset: 0x00B2F064
		public byte Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x0602055B RID: 132443 RVA: 0x00B30EBC File Offset: 0x00B2F0BC
		internal static ActionParameter ReadXml(XmlReader xmlReader, ParseContext parseContext, Action action, PackageContents packageContents, IMetadataCatalog metadataCatalog)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (action == null)
			{
				throw new ArgumentNullException("action");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			return ActionParameterParser.ReadXml<ActionParameter>(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, byte index)
			{
				ActionParameter actionParameter2 = new ActionParameter(name, null, index, action);
				actionParameter2.SetDefaultDisplayName((displayName != null) ? displayName : name);
				return actionParameter2;
			}, delegate(ActionParameter actionParameter)
			{
				actionParameter.ReadResources(xmlReader, parseContext, packageContents);
			}, (ActionParameter actionParameter3) => actionParameter3);
		}

		// Token: 0x0602055C RID: 132444 RVA: 0x00B30FE4 File Offset: 0x00B2F1E4
		internal static ActionParameter MergeXml(XmlReader xmlReader, ParseContext parseContext, Action action, PackageContents packageContents, IMetadataCatalog metadataCatalog)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (action == null)
			{
				throw new ArgumentNullException("action");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
			}
			return ActionParameterParser.MergeXml<ActionParameter>(xmlReader, parseContext, packageContents, delegate(string name)
			{
				IActionParameter actionParameter2 = null;
				action.GetActionParameters().TryGetValue(name, out actionParameter2);
				return (ActionParameter)actionParameter2;
			}, delegate(ActionParameter actionParameter)
			{
				actionParameter.ReadResources(xmlReader, parseContext, packageContents);
			});
		}

		// Token: 0x0602055D RID: 132445 RVA: 0x00B310B0 File Offset: 0x00B2F2B0
		internal static string ConstructParameterName(string typeDescriptorName, byte idOrdinal)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}[{1}]", new object[] { typeDescriptorName, idOrdinal });
		}

		// Token: 0x0401A864 RID: 108644
		private Action action;

		// Token: 0x0401A865 RID: 108645
		private byte index;
	}
}
