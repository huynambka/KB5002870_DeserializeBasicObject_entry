using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Taxonomy;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:TermProperty runat=\"server\" />")]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:TermProperty")]
public sealed class TermProperty : WebPart
{
	internal enum SupportedProperty
	{
		Name = 1,
		Description = 2,
		Path = 4,
		ID = 8,
		CustomProperty = 16,
		Unknown = 0
	}

	private const string PathDelimiterLTR = " > ";

	private const string PathDelimiterRTL = " < ";

	internal static readonly char[] CustomPropertyDelimiters = new char[1] { ':' };

	private static readonly string SemicolonDelimiter = ';'.ToString(CultureInfo.InvariantCulture);

	private static Func<Term> contextTermCallback = null;

	private Term term;

	private bool errorCannotFindTerm;

	[DefaultValue("")]
	[LocalizedCategory("TermPropertyToolPart_Category")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable]
	[WebDisplayName("Term Store ID")]
	public Guid TermStoreID { get; set; }

	[DefaultValue("")]
	[LocalizedCategory("TermPropertyToolPart_Category")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable]
	[WebDisplayName("Term Set ID")]
	public Guid TermSetID { get; set; }

	[DefaultValue("")]
	[LocalizedCategory("TermPropertyToolPart_Category")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable]
	[WebDisplayName("Term ID")]
	public Guid TermID { get; set; }

	[DefaultValue(SupportedProperty.Name)]
	[LocalizedCategory("TermPropertyToolPart_Category")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable]
	[WebDescription("Property of the term to render (e.g. Name, Description, Path, ID or a custom property).")]
	[WebDisplayName("Render Property")]
	public string Property { get; set; }

	internal Term GetConfiguredTerm()
	{
		Term result = null;
		if (TermStoreID != Guid.Empty && TermID != Guid.Empty)
		{
			result = TaxonomyContext.GetTerm(TermStoreID, TermSetID, TermID);
		}
		return result;
	}

	internal void ApplyConfiguredTerm()
	{
		term = GetConfiguredTerm();
		if (term == null && TermStoreID != Guid.Empty && TermID != Guid.Empty)
		{
			ULS.SendTraceTag(86155u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Cannot find term. Web part ClientID={0}, TermStoreID={1}, TermSetID={2}, TermID={3}", ((Control)(object)this).ClientID, TermStoreID, TermSetID, TermID);
			errorCannotFindTerm = true;
		}
	}

	internal void ClearConfiguredTerm()
	{
		term = null;
	}

	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		ApplyConfiguredTerm();
		((WebPart)this).SuppressWebPartChrome = true;
		((Control)this).OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (term == null)
		{
			ApplyConfiguredTerm();
			if (term == null)
			{
				term = GetContextTerm();
			}
		}
		if (string.IsNullOrEmpty(Property))
		{
			Property = SupportedProperty.Name.ToString();
		}
		((WebPart)this).OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		CommonUtilities.ConfirmNotNull(writer, "writer");
		if (!errorCannotFindTerm && term != null)
		{
			string customPropertyKey;
			SupportedProperty supportedProperty = ParseSupportedProperty(Property, out customPropertyKey);
			string supportedPropertyValue = GetSupportedPropertyValue(term, supportedProperty, customPropertyKey);
			if (!string.IsNullOrWhiteSpace(supportedPropertyValue))
			{
				if (supportedProperty == SupportedProperty.CustomProperty && customPropertyKey.Equals("_Sys_Nav_CategoryImageUrl", StringComparison.OrdinalIgnoreCase))
				{
					writer.Write("<img src=\"" + SPHttpUtility.HtmlEncode(supportedPropertyValue) + "\" />");
				}
				else
				{
					writer.Write(SPHttpUtility.HtmlEncode(supportedPropertyValue));
				}
			}
		}
		else if (PageUtility.IsPageCurrentlyInSomeEditMode(((Control)(object)this).Page) && ((WebPart)this).Zone != null && !((WebPart)this).IsStatic && !((WebPart)this).IsStandalone)
		{
			string formattedString = Resources.GetFormattedString("TermPropertyToolPart_ConfigureShortcut", "<a href=\"#\" onclick=\"" + ToolPane.GetShowToolPaneEvent((WebPart)(object)this, WebPartManager.EditDisplayMode) + "\">", "</a>");
			writer.Write(formattedString);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		return (ToolPart[])(object)new ToolPart[2]
		{
			new TermPropertyToolPart(),
			(ToolPart)new WebPartToolPart()
		};
	}

	internal static void RegisterContextTermCallback(Func<Term> callback)
	{
		contextTermCallback = callback;
	}

	internal static Term GetContextTerm()
	{
		if (contextTermCallback != null)
		{
			return contextTermCallback();
		}
		return null;
	}

	internal static SupportedProperty ParseSupportedProperty(string property)
	{
		string customPropertyKey;
		return ParseSupportedProperty(property, out customPropertyKey);
	}

	internal static SupportedProperty ParseSupportedProperty(string property, out string customPropertyKey)
	{
		customPropertyKey = string.Empty;
		SupportedProperty result = SupportedProperty.Unknown;
		if (property != null && !string.IsNullOrWhiteSpace(property))
		{
			string[] array = property.Split(CustomPropertyDelimiters, 2);
			if (array.Length > 0 && Enum.TryParse<SupportedProperty>(array[0].Trim(), ignoreCase: true, out result))
			{
				if (!Enum.IsDefined(typeof(SupportedProperty), result))
				{
					result = SupportedProperty.Unknown;
				}
				if (result == SupportedProperty.CustomProperty)
				{
					if (array.Length == 2)
					{
						string text = array[1].Trim();
						if (!string.IsNullOrEmpty(text))
						{
							try
							{
								CommonValidator.ValidatePropertyName(text, string.Empty);
								customPropertyKey = text;
							}
							catch (ArgumentNullException)
							{
							}
							catch (ArgumentException)
							{
							}
						}
					}
					if (string.IsNullOrEmpty(customPropertyKey))
					{
						result = SupportedProperty.Unknown;
					}
				}
				else if (array.Length != 1)
				{
					result = SupportedProperty.Unknown;
				}
			}
		}
		return result;
	}

	internal static string GetSupportedPropertyValue(Term term, SupportedProperty property, string customPropertyKey = "")
	{
		CommonUtilities.ConfirmNotNull(term, "term");
		using (term.TermStore.BeginReaderElevation())
		{
			string value = string.Empty;
			switch (property)
			{
			case SupportedProperty.Name:
				value = term.Name;
				break;
			case SupportedProperty.Description:
				value = term.GetDescription(CultureInfo.CurrentUICulture.LCID);
				break;
			case SupportedProperty.Path:
			{
				string path = term.GetPath(CultureInfo.CurrentUICulture.LCID);
				bool flag2 = SPRegionalSettings.IsRightToLeftLocale(CultureInfo.CurrentUICulture.LCID);
				value = path.Replace(SemicolonDelimiter, flag2 ? " < " : " > ");
				break;
			}
			case SupportedProperty.ID:
				value = term.Id.ToString();
				break;
			case SupportedProperty.CustomProperty:
			{
				bool flag = false;
				if (!string.IsNullOrWhiteSpace(customPropertyKey))
				{
					flag = term.LocalCustomProperties.TryGetValue(customPropertyKey, out value);
					if (!flag)
					{
						flag = term.CustomProperties.TryGetValue(customPropertyKey, out value);
					}
				}
				if (!flag)
				{
					ULS.SendTraceTag(86157u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "TermProperty.GetSupportedPropertyValue() - unsupported custom property key '{0}' requested", (customPropertyKey == null) ? string.Empty : customPropertyKey.ToString());
				}
				break;
			}
			default:
				ULS.SendTraceTag(86158u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "TermProperty.GetSupportedPropertyValue() - unsupported property '{0}' requested", property.ToString());
				break;
			}
			return value;
		}
	}
}
