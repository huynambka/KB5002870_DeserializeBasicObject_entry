using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:tocpart")]
public sealed class TOCPart : TableOfContentsWebPart
{
	private bool savePropertySet;

	private bool defaultValuesApplied;

	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool DefaultValuesApplied
	{
		get
		{
			return defaultValuesApplied;
		}
		set
		{
			defaultValuesApplied = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void AfterDeserialize()
	{
		checked
		{
			try
			{
				ApplyDefaultValues();
				UnknownXmlElementCollection unknownXmlElements = ((WebPart)this).UnknownXmlElements;
				for (int num = ((CollectionBase)(object)unknownXmlElements).Count - 1; num >= 0; num--)
				{
					XmlElement xmlElement = unknownXmlElements[num];
					ProcessUnknownProperty(xmlElement);
					unknownXmlElements.Remove(xmlElement);
					SetSavePropertyWhenUnload();
				}
				((WebPart)this).AfterDeserialize();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(926509165u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Unexpected, "AfterDeserialize failed with the following error: " + ex.ToString());
			}
		}
	}

	private void ProcessUnknownProperty(XmlElement unknownProperty)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		string name = unknownProperty.Name;
		string innerXml = unknownProperty.InnerXml;
		switch (name)
		{
		case "NumberOfTopLevelColumns":
		{
			int result = 0;
			if (int.TryParse(innerXml, out result))
			{
				((LevelHierarchyWebPart)this).DisplayColumns = result;
			}
			break;
		}
		case "CategoryID":
		{
			Guid anchorGuid = Guid.Empty;
			try
			{
				anchorGuid = new Guid(innerXml);
			}
			catch (ArgumentNullException)
			{
				anchorGuid = Guid.Empty;
			}
			catch (FormatException)
			{
				anchorGuid = Guid.Empty;
			}
			if (anchorGuid == Guid.Empty)
			{
				break;
			}
			Guid siteId = SPContext.Current.Site.ID;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Expected O, but got Unknown
				//IL_0032: Expected O, but got Unknown
				SPSite val = new SPSite(siteId);
				try
				{
					if (val != null)
					{
						SPWeb val2 = null;
						try
						{
							val2 = val.OpenWeb(anchorGuid);
							((TableOfContentsWebPart)this).AnchorLocation = val2.ServerRelativeUrl;
							return;
						}
						catch (SPException ex3)
						{
							SPException ex4 = ex3;
							ULS.SendTraceTag(926509166u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.High, "Can not get ServerRelativeUrl for web with id {0} due to {1}", anchorGuid.ToString(), ((object)ex4).ToString());
							return;
						}
						finally
						{
							if (val2 != null)
							{
								val2.Close();
								val2 = null;
							}
						}
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			});
			break;
		}
		}
	}

	private void ApplyDefaultValues()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		if (DefaultValuesApplied)
		{
			return;
		}
		((LevelHierarchyWebPart)this).DisplayColumns = 2;
		((TableOfContentsWebPart)this).ShowPages = false;
		Guid siteId = SPContext.Current.Site.ID;
		Guid webId = SPContext.Current.Web.ID;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPSite val = new SPSite(siteId);
			try
			{
				SPWeb val2 = null;
				try
				{
					val2 = val.OpenWeb(webId);
					if (val2 != null)
					{
						((TableOfContentsWebPart)this).AnchorLocation = val2.ServerRelativeUrl;
					}
				}
				finally
				{
					if (val2 != null)
					{
						val2.Close();
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		DefaultValuesApplied = true;
		SetSavePropertyWhenUnload();
	}

	private void SetSavePropertyWhenUnload()
	{
		//IL_0012: Expected O, but got Unknown
		if (!savePropertySet)
		{
			try
			{
				((WebPart)this).SaveProperties = true;
			}
			catch (WebPartPageUserException ex)
			{
				WebPartPageUserException ex2 = ex;
				((WebPart)this).SaveProperties = false;
				ULS.SendTraceTag(926509167u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.High, "Trying to save webpart properties in AfterDeserialize failed with the following error: " + ((object)ex2).ToString());
			}
			savePropertySet = true;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		SQM.SetDpBitsOr(SQMDP.DATAID_UPGRADEWEBCONTROLSOM, 1u);
		((CmsDataFormWebPart)this).OnInit(e);
	}
}
