using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001333 RID: 4915
	internal sealed class SPCustomFeatureUpgradeAction : SPFeatureUpgradeAction
	{
		// Token: 0x17003B29 RID: 15145
		// (get) Token: 0x0600C4BB RID: 50363 RVA: 0x004F6F1F File Offset: 0x004F511F
		internal static string RootTag
		{
			get
			{
				return "CustomUpgradeAction";
			}
		}

		// Token: 0x17003B2A RID: 15146
		// (get) Token: 0x0600C4BC RID: 50364 RVA: 0x004F6F26 File Offset: 0x004F5126
		internal override string ActionName
		{
			get
			{
				if (this.m_actionName == null)
				{
					this.m_actionName = base.ActionName + "." + this.Name;
				}
				return this.m_actionName;
			}
		}

		// Token: 0x17003B2B RID: 15147
		// (get) Token: 0x0600C4BD RID: 50365 RVA: 0x004F6F52 File Offset: 0x004F5152
		internal string Name
		{
			get
			{
				if (this.m_name == null)
				{
					this.m_name = SPUtility.XmlGetAttrVal(base.XmlDefinition, "Name");
				}
				return this.m_name;
			}
		}

		// Token: 0x17003B2C RID: 15148
		// (get) Token: 0x0600C4BE RID: 50366 RVA: 0x004F6F78 File Offset: 0x004F5178
		internal IDictionary<string, string> Parameters
		{
			get
			{
				if (this.m_parameters == null)
				{
					this.m_parameters = new Dictionary<string, string>();
					string text = SPFeatureDefinition.WssPrefix + "Parameters";
					XmlNode xmlNode = base.XmlDefinition.SelectSingleNode(text, base.NamespaceManager);
					if (xmlNode != null)
					{
						text = SPFeatureDefinition.WssPrefix + "Parameter";
						XmlNodeList xmlNodeList = xmlNode.SelectNodes(text, base.NamespaceManager);
						if (xmlNodeList != null)
						{
							foreach (object obj in xmlNodeList)
							{
								XmlNode xmlNode2 = (XmlNode)obj;
								string text2 = SPUtility.XmlGetAttrVal(xmlNode2, "Name");
								if (text2 != null)
								{
									this.m_parameters[text2] = xmlNode2.InnerText;
								}
							}
						}
					}
				}
				return this.m_parameters;
			}
		}

		// Token: 0x17003B2D RID: 15149
		// (get) Token: 0x0600C4BF RID: 50367 RVA: 0x004F7054 File Offset: 0x004F5254
		internal string ReceiverAssembly
		{
			get
			{
				this.EnsureReceiver();
				return this.m_receiverAssembly;
			}
		}

		// Token: 0x17003B2E RID: 15150
		// (get) Token: 0x0600C4C0 RID: 50368 RVA: 0x004F7062 File Offset: 0x004F5262
		internal string ReceiverClass
		{
			get
			{
				this.EnsureReceiver();
				return this.m_receiverClass;
			}
		}

		// Token: 0x0600C4C1 RID: 50369 RVA: 0x004F7070 File Offset: 0x004F5270
		internal SPFeatureReceiver GetReceiverObject()
		{
			if (this.m_receiverObject == null)
			{
				Assembly assembly = null;
				try
				{
					assembly = Assembly.Load(this.ReceiverAssembly);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(963014253U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, SPResource.GetString("FeatureLoadUpgradeAssemblyFailed", new object[]
					{
						this.ReceiverAssembly,
						base.FeatureDefinition.Id.ToString()
					}) + ": " + ex.ToString());
				}
				if (assembly == null)
				{
					string text = this.ReceiverAssembly.Replace("14.0.0.0", "15.0.0.0");
					try
					{
						assembly = Assembly.Load(text);
					}
					catch (Exception ex2)
					{
						throw new ArgumentException(SPResource.GetString("FeatureLoadUpgradeAssemblyFailed", new object[]
						{
							text,
							base.FeatureDefinition.Id.ToString()
						}) + ": " + ex2.ToString());
					}
				}
				try
				{
					Type type = assembly.GetType(this.ReceiverClass);
					this.m_receiverObject = (SPFeatureReceiver)Activator.CreateInstance(type);
				}
				catch (Exception ex3)
				{
					throw new InvalidOperationException(SPResource.GetString("FeatureCreateUpgradeReceiverFailed", new object[]
					{
						this.ReceiverAssembly,
						this.ReceiverClass,
						base.FeatureDefinition.DisplayName,
						base.FeatureDefinition.Id.ToString()
					}) + ": " + ex3.ToString());
				}
			}
			return this.m_receiverObject;
		}

		// Token: 0x0600C4C2 RID: 50370 RVA: 0x004F7230 File Offset: 0x004F5430
		private void EnsureReceiver()
		{
			if (!this.m_receiverInitialized)
			{
				this.m_receiverAssembly = SPUtility.XmlGetAttrVal(base.XmlDefinition, "ReceiverAssembly");
				this.m_receiverClass = SPUtility.XmlGetAttrVal(base.XmlDefinition, "ReceiverClass");
				if (null == this.m_receiverAssembly != (null == this.m_receiverClass))
				{
					throw new ArgumentException(SPResource.GetString("FeatureCreateUpgradeReceiverFailed", new object[]
					{
						this.m_receiverAssembly,
						this.m_receiverClass,
						base.FeatureDefinition.DisplayName,
						base.FeatureDefinition.Id.ToString()
					}));
				}
				if (this.m_receiverAssembly == null)
				{
					this.m_receiverAssembly = base.UpgradeActionsDefinition.ReceiverAssembly;
					this.m_receiverClass = base.UpgradeActionsDefinition.ReceiverClass;
				}
				this.m_receiverInitialized = true;
			}
		}

		// Token: 0x0600C4C3 RID: 50371 RVA: 0x004F7310 File Offset: 0x004F5510
		internal override void Upgrading(SPFeatureReceiverProperties props, SPWebApplication webapp, SPSite site, SPWeb web, bool fForce)
		{
			if (this.ReceiverAssembly == null || this.ReceiverClass == null)
			{
				ULS.SendTraceTag(591554U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Feature Upgrade: Upgrading Feature '{0}' (ID: '{1}').  Error calling CustomUpgradeAction '{2}', " + ((this.ReceiverAssembly == null) ? "ReceiverAssembly" : "ReceiverClass") + " not specified.", new object[]
				{
					base.FeatureDefinition.DisplayName,
					base.FeatureDefinition.Id.ToString(),
					this.Name
				}));
				return;
			}
			bool flag = false;
			try
			{
				if (this.GetReceiverObject() != null)
				{
					flag = true;
				}
			}
			catch (ArgumentException)
			{
			}
			catch (InvalidOperationException)
			{
			}
			if (base.FeatureDefinition.FeatureDefinitionScope == SPFeatureDefinitionScope.Web)
			{
				return;
			}
			if (!flag && base.FeatureDefinition.FeatureDefinitionScope == SPFeatureDefinitionScope.Site)
			{
				Verify.IsTrueTag(1717908533U, ULSCat.msoulscat_WSS_UserCode, base.FeatureDefinition.Scope == SPFeatureScope.Site || base.FeatureDefinition.Scope == SPFeatureScope.Web, SPResource.GetString("OnlySiteAndWebScopedFeaturesSupported", new object[0]), new object[0]);
				string text = null;
				string text2 = null;
				string text3 = null;
				string text4 = null;
				try
				{
					base.FeatureDefinition.DoSPUserFeatureCallout(site, web, SPFeatureCallOutOperation.FeatureUpgrading, text, text2, text3, text4, this.Name, this.Parameters);
					return;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1731225465U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Feature receiver assembly '{0}', class '{1}', method '{2}' for feature '{3}' threw an exception: {4}", new object[]
					{
						this.ReceiverAssembly,
						this.ReceiverClass,
						"CustomUpgradeAction:" + this.Name,
						base.FeatureDefinition.Id.ToString(),
						ex.ToString()
					}));
					throw;
				}
			}
			try
			{
				SPFeatureReceiver receiverObject = this.GetReceiverObject();
				if (receiverObject != null)
				{
					receiverObject.FeatureUpgrading(props, this.Name, this.Parameters);
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(963014254U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Feature receiver assembly '{0}', class '{1}', method '{2}' for feature '{3}' threw an exception: {4}", new object[]
				{
					this.ReceiverAssembly,
					this.ReceiverClass,
					"CustomUpgradeAction:" + this.Name,
					base.FeatureDefinition.Id.ToString(),
					ex2.ToString()
				}));
				throw;
			}
		}

		// Token: 0x0600C4C4 RID: 50372 RVA: 0x004F75B0 File Offset: 0x004F57B0
		internal override void Validate()
		{
			base.Validate();
			this.EnsureReceiver();
		}

		// Token: 0x040073A1 RID: 29601
		internal const string m_tagCustomUpgradeAction = "CustomUpgradeAction";

		// Token: 0x040073A2 RID: 29602
		internal const string m_tagParameters = "Parameters";

		// Token: 0x040073A3 RID: 29603
		internal const string m_tagParameter = "Parameter";

		// Token: 0x040073A4 RID: 29604
		internal const string m_attrName = "Name";

		// Token: 0x040073A5 RID: 29605
		private bool m_receiverInitialized;

		// Token: 0x040073A6 RID: 29606
		private string m_name;

		// Token: 0x040073A7 RID: 29607
		private string m_actionName;

		// Token: 0x040073A8 RID: 29608
		private IDictionary<string, string> m_parameters;

		// Token: 0x040073A9 RID: 29609
		private string m_receiverAssembly;

		// Token: 0x040073AA RID: 29610
		private string m_receiverClass;

		// Token: 0x040073AB RID: 29611
		private SPFeatureReceiver m_receiverObject;
	}
}
