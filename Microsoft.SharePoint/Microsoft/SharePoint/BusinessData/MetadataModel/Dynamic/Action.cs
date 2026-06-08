using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic
{
	// Token: 0x02003683 RID: 13955
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class Action : MetadataObject, IAction, IMetadataObject, IMetadataStruct
	{
		// Token: 0x0602054C RID: 132428 RVA: 0x00B3098C File Offset: 0x00B2EB8C
		internal Action(string name, IDynamicMetadataProvider provider, string url, string imageUrl, bool isOpenedInNewWindow, byte position, Entity entity)
			: base(name, provider)
		{
			if (string.IsNullOrEmpty(url))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadUrl"), "url");
			}
			if (url.Length > 2080)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadUrlLength"), "url");
			}
			if (imageUrl != null && imageUrl.Length > 2080)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadImageUrlLength"), "imageUrl");
			}
			if (position == 0)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadPosition"), "position");
			}
			this.entity = entity;
			this.position = position;
			this.isOpenedInNewWindow = isOpenedInNewWindow;
			this.url = url;
			this.imageUrl = imageUrl;
		}

		// Token: 0x0602054D RID: 132429 RVA: 0x00B30A5B File Offset: 0x00B2EC5B
		public INamedActionParameterDictionary GetActionParameters()
		{
			if (this.napd == null)
			{
				if (base.DynamicMetadataProvider != null)
				{
					this.napd = base.DynamicMetadataProvider.GetActionParameters(this);
				}
				else
				{
					this.napd = new NamedActionParameterDictionary(0);
				}
			}
			return this.napd;
		}

		// Token: 0x0602054E RID: 132430 RVA: 0x00B30A93 File Offset: 0x00B2EC93
		public IDataClass GetDataClass()
		{
			return this.entity;
		}

		// Token: 0x0602054F RID: 132431 RVA: 0x00B30A9C File Offset: 0x00B2EC9C
		public string GetParameterizedUrl(IInstance instance)
		{
			INamedActionParameterDictionary actionParameters = this.GetActionParameters();
			if (actionParameters.Count <= 0)
			{
				return this.Url;
			}
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			return instance.GetActionUrl(this);
		}

		// Token: 0x1700A582 RID: 42370
		// (get) Token: 0x06020550 RID: 132432 RVA: 0x00B30AD5 File Offset: 0x00B2ECD5
		public string ImageUrl
		{
			get
			{
				return this.imageUrl;
			}
		}

		// Token: 0x1700A583 RID: 42371
		// (get) Token: 0x06020551 RID: 132433 RVA: 0x00B30ADD File Offset: 0x00B2ECDD
		public bool IsOpenedInNewWindow
		{
			get
			{
				return this.isOpenedInNewWindow;
			}
		}

		// Token: 0x1700A584 RID: 42372
		// (get) Token: 0x06020552 RID: 132434 RVA: 0x00B30AE5 File Offset: 0x00B2ECE5
		public byte Position
		{
			get
			{
				return this.position;
			}
		}

		// Token: 0x1700A585 RID: 42373
		// (get) Token: 0x06020553 RID: 132435 RVA: 0x00B30AED File Offset: 0x00B2ECED
		public string Url
		{
			get
			{
				return this.url;
			}
		}

		// Token: 0x06020554 RID: 132436 RVA: 0x00B30AF5 File Offset: 0x00B2ECF5
		public bool DoesWorkWith(IView view)
		{
			return DataClassRuntime.Instance.DoesActionWorkWithView(this, view);
		}

		// Token: 0x06020555 RID: 132437 RVA: 0x00B30B8C File Offset: 0x00B2ED8C
		internal static Action ReadXml(XmlReader xmlReader, ParseContext parseContext, Entity entity, PackageContents packageContents, IMetadataCatalog metadataCatalog)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			return ActionParser.ReadXml<Action, ActionParameter>(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, byte position, bool isOpenedInNewWindow, string url, string imageUrl)
			{
				Action action2 = new Action(name, null, url, imageUrl, isOpenedInNewWindow, position, entity);
				action2.SetDefaultDisplayName((displayName != null) ? displayName : name);
				return action2;
			}, delegate(Action action)
			{
				action.ReadResources(xmlReader, parseContext, packageContents);
			}, delegate(Action action)
			{
				ActionParameter actionParameter = ActionParameter.ReadXml(xmlReader, parseContext, action, packageContents, metadataCatalog);
				action.AddActionParameter(actionParameter);
				return actionParameter;
			});
		}

		// Token: 0x06020556 RID: 132438 RVA: 0x00B30CC8 File Offset: 0x00B2EEC8
		internal static Action MergeXml(XmlReader xmlReader, ParseContext parseContext, Entity entity, PackageContents packageContents, IMetadataCatalog metadataCatalog)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
			}
			return ActionParser.MergeXml<Action, ActionParameter>(xmlReader, parseContext, packageContents, delegate(string name)
			{
				IAction action2 = null;
				entity.GetActions().TryGetValue(name, out action2);
				return (Action)action2;
			}, delegate(Action action)
			{
				action.ReadResources(xmlReader, parseContext, packageContents);
			}, (Action action3) => ActionParameter.MergeXml(xmlReader, parseContext, action3, packageContents, metadataCatalog));
		}

		// Token: 0x06020557 RID: 132439 RVA: 0x00B30D98 File Offset: 0x00B2EF98
		private void AddActionParameter(ActionParameter actionParameter)
		{
			NamedActionParameterDictionary namedActionParameterDictionary = this.GetActionParameters() as NamedActionParameterDictionary;
			if (namedActionParameterDictionary == null)
			{
				if (this.napd != null)
				{
					namedActionParameterDictionary = new NamedActionParameterDictionary(this.napd.Count);
					using (IEnumerator<KeyValuePair<string, IActionParameter>> enumerator = this.napd.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<string, IActionParameter> keyValuePair = enumerator.Current;
							namedActionParameterDictionary.Set(keyValuePair.Key, keyValuePair.Value);
						}
						goto IL_006B;
					}
				}
				namedActionParameterDictionary = new NamedActionParameterDictionary();
				IL_006B:
				this.napd = namedActionParameterDictionary;
			}
			namedActionParameterDictionary.Set(actionParameter.Name, actionParameter);
		}

		// Token: 0x0401A85E RID: 108638
		private Entity entity;

		// Token: 0x0401A85F RID: 108639
		private NamedActionParameterDictionary napd;

		// Token: 0x0401A860 RID: 108640
		private string url;

		// Token: 0x0401A861 RID: 108641
		private string imageUrl;

		// Token: 0x0401A862 RID: 108642
		private byte position;

		// Token: 0x0401A863 RID: 108643
		private bool isOpenedInNewWindow;
	}
}
