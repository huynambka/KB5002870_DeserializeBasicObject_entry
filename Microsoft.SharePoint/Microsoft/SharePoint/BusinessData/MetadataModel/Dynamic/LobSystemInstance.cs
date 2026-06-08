using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic
{
	// Token: 0x02003692 RID: 13970
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class LobSystemInstance : MetadataObject, ILobSystemInstance, IMetadataObject, IMetadataStruct, IParseContextLobSystemInstance, IParseContextMetadataObject
	{
		// Token: 0x06020637 RID: 132663 RVA: 0x00B367B6 File Offset: 0x00B349B6
		internal LobSystemInstance(string name, IDynamicMetadataProvider provider, LobSystem lobSystem)
			: base(name, provider)
		{
			if (lobSystem == null)
			{
				throw new ArgumentNullException("lobSystem");
			}
			this.lobSystem = lobSystem;
		}

		// Token: 0x06020638 RID: 132664 RVA: 0x00B367E0 File Offset: 0x00B349E0
		public ILobSystem GetLobSystem()
		{
			return this.lobSystem;
		}

		// Token: 0x06020639 RID: 132665 RVA: 0x00B367E8 File Offset: 0x00B349E8
		public INamespacedDataClassDictionaryDictionary GetDataClasses()
		{
			return this.GetLobSystem().GetDataClasses();
		}

		// Token: 0x0602063A RID: 132666 RVA: 0x00B367F5 File Offset: 0x00B349F5
		public INamespacedEntityDictionaryDictionary GetEntities()
		{
			return this.GetLobSystem().GetEntities();
		}

		// Token: 0x0602063B RID: 132667 RVA: 0x00B36802 File Offset: 0x00B34A02
		public void OpenConnection()
		{
			LobSystemInstanceRuntime.Instance.OpenConnection(this, this.threadConnectionDictionary);
		}

		// Token: 0x0602063C RID: 132668 RVA: 0x00B36815 File Offset: 0x00B34A15
		public void AssociateConnection(object connection)
		{
			LobSystemInstanceRuntime.Instance.AssociateConnection(this, this.threadConnectionDictionary, connection);
		}

		// Token: 0x0602063D RID: 132669 RVA: 0x00B36829 File Offset: 0x00B34A29
		public void DisassociateConnection()
		{
			LobSystemInstanceRuntime.Instance.DisassociateConnection(this, this.threadConnectionDictionary);
		}

		// Token: 0x1700A5A9 RID: 42409
		// (get) Token: 0x0602063E RID: 132670 RVA: 0x00B3683C File Offset: 0x00B34A3C
		public object CurrentConnection
		{
			get
			{
				return LobSystemInstanceRuntime.Instance.GetCurrentConnection(this, this.threadConnectionDictionary);
			}
		}

		// Token: 0x0602063F RID: 132671 RVA: 0x00B3684F File Offset: 0x00B34A4F
		public void CloseConnection()
		{
			LobSystemInstanceRuntime.Instance.CloseConnection(this, this.threadConnectionDictionary);
		}

		// Token: 0x06020640 RID: 132672 RVA: 0x00B36862 File Offset: 0x00B34A62
		public void FlushConnections()
		{
			LobSystemInstanceRuntime.Instance.FlushConnections(this, this.threadConnectionDictionary);
		}

		// Token: 0x1700A5AA RID: 42410
		// (get) Token: 0x06020641 RID: 132673 RVA: 0x00B36875 File Offset: 0x00B34A75
		internal IMetadataCatalog MetadataCatalog
		{
			get
			{
				return this.metadataCatalog;
			}
		}

		// Token: 0x06020642 RID: 132674 RVA: 0x00B368CC File Offset: 0x00B34ACC
		internal static LobSystemInstance ReadXml(XmlReader xmlReader, ParseContext parseContext, LobSystem lobSystem, PackageContents packageContents, IMetadataCatalog metadataCatalog)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (lobSystem == null)
			{
				throw new ArgumentNullException("lobSystem");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			LobSystemInstance lobSystemInstance3 = LobSystemInstanceParser.ReadXml<LobSystemInstance>(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached)
			{
				LobSystemInstance lobSystemInstance2 = new LobSystemInstance(name, null, lobSystem);
				lobSystemInstance2.SetDefaultDisplayName((displayName != null) ? displayName : name);
				return lobSystemInstance2;
			}, delegate(LobSystemInstance lobSystemInstance)
			{
				lobSystemInstance.ReadResources(xmlReader, parseContext, packageContents);
			});
			lobSystemInstance3.metadataCatalog = metadataCatalog;
			return lobSystemInstance3;
		}

		// Token: 0x06020643 RID: 132675 RVA: 0x00B369F0 File Offset: 0x00B34BF0
		internal static LobSystemInstance MergeXml(XmlReader xmlReader, ParseContext parseContext, LobSystem lobSystem, PackageContents packageContents, IMetadataCatalog metadataCatalog)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (lobSystem == null)
			{
				throw new ArgumentNullException("lobSystem");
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
			LobSystemInstance lobSystemInstance = LobSystemInstanceParser.MergeXml<LobSystemInstance>(xmlReader, parseContext, packageContents, delegate(string name)
			{
				ILobSystemInstance lobSystemInstance3 = null;
				lobSystem.GetLobSystemInstances().TryGetValue(name, out lobSystemInstance3);
				return (LobSystemInstance)lobSystemInstance3;
			}, delegate(LobSystemInstance lobSystemInstance2)
			{
				lobSystemInstance2.ReadResources(xmlReader, parseContext, packageContents);
			});
			lobSystemInstance.metadataCatalog = metadataCatalog;
			return lobSystemInstance;
		}

		// Token: 0x0401A89C RID: 108700
		private LobSystem lobSystem;

		// Token: 0x0401A89D RID: 108701
		private IMetadataCatalog metadataCatalog;

		// Token: 0x0401A89E RID: 108702
		private IDictionary<Thread, object> threadConnectionDictionary = new Dictionary<Thread, object>();
	}
}
