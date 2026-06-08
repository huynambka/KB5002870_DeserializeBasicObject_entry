using System;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public static class SPQueryGenerator
{
	private const uint SharingQueryLimit = 1u;

	internal static SPQuery GenerateItemSharingSpQuery(SPListItem doc)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		if (doc == null)
		{
			ULS.SendTraceTag(18720005u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "GenerateItemSharingSpQuery: Given document cannot be null.");
			return null;
		}
		string query = GenerateSharingInvitationQueryString(doc.Web.ID, doc.UniqueId);
		SPQuery val = new SPQuery();
		val.RowLimit = 1u;
		val.ViewFields = "<FieldRef Name=\"ID\"/>";
		val.Query = query;
		return val;
	}

	internal static SPQuery GenerateItemSharingSpQuery(SPListItem doc, int invitationStatus)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		if (doc == null)
		{
			ULS.SendTraceTag(18720006u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "GenerateItemSharingSpQuery: Given document cannot be null.");
			return null;
		}
		string query = GenerateSharingInvitationQueryString(doc.Web.ID, doc.UniqueId, invitationStatus);
		SPQuery val = new SPQuery();
		val.RowLimit = 1u;
		val.ViewFields = "<FieldRef Name=\"ID\"/>";
		val.Query = query;
		return val;
	}

	internal static SPQuery GenerateItemSharingSpQuery(SPListItem doc, int invitationStatus, DateTime expirationDate)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		if (doc == null)
		{
			ULS.SendTraceTag(18720007u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "GenerateItemSharingSpQuery: Given document cannot be null.");
			return null;
		}
		string query = GenerateSharingInvitationQueryString(doc.Web.ID, doc.UniqueId, invitationStatus, expirationDate);
		SPQuery val = new SPQuery();
		val.RowLimit = 1u;
		val.ViewFields = "<FieldRef Name=\"ID\"/>";
		val.Query = query;
		return val;
	}

	internal static SPQuery GenerateSiteSharingSpQuery(SPSite contentSite)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		if (contentSite == null)
		{
			ULS.SendTraceTag(18720008u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "GenerateSiteSharingSpQuery: Given contentSite cannot be null.");
			return null;
		}
		string query = GenerateSharingInvitationQueryString(contentSite.RootWeb.ID, Guid.Empty);
		SPQuery val = new SPQuery();
		val.RowLimit = 1u;
		val.ViewFields = "<FieldRef Name=\"ID\"/>";
		val.Query = query;
		return val;
	}

	internal static SPQuery GenerateSiteSharingSpQuery(SPSite contentSite, int invitationStatus)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		if (contentSite == null)
		{
			ULS.SendTraceTag(18720009u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "GenerateSiteSharingSpQuery: Given contentSite cannot be null.");
			return null;
		}
		string query = GenerateSharingInvitationQueryString(contentSite.RootWeb.ID, Guid.Empty, invitationStatus);
		SPQuery val = new SPQuery();
		val.RowLimit = 1u;
		val.ViewFields = "<FieldRef Name=\"ID\"/>";
		val.Query = query;
		return val;
	}

	internal static SPQuery GenerateSiteSharingSpQuery(SPSite contentSite, int invitationStatus, DateTime expirationDate)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		if (contentSite == null)
		{
			ULS.SendTraceTag(18720010u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "GenerateSiteSharingSpQuery: Given contentSite cannot be null.");
			return null;
		}
		string query = GenerateSharingInvitationQueryString(contentSite.RootWeb.ID, Guid.Empty, invitationStatus, expirationDate);
		SPQuery val = new SPQuery();
		val.RowLimit = 1u;
		val.ViewFields = "<FieldRef Name=\"ID\"/>";
		val.Query = query;
		return val;
	}

	internal static string GenerateSharingInvitationQueryString(Guid requestedWebId, Guid requestedListItemId, int invitationStatus, DateTime expirationDate)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Where>");
		stringBuilder.Append("<And>");
		stringBuilder.Append("<And>");
		stringBuilder.Append("<And>");
		stringBuilder.Append("<Eq>");
		stringBuilder.Append("<FieldRef Name=\"RequestedWebId\"/>");
		stringBuilder.Append("<Value Type=\"Guid\">" + requestedWebId.ToString() + "</Value>");
		stringBuilder.Append("</Eq>");
		stringBuilder.Append("<Eq>");
		stringBuilder.Append("<FieldRef Name=\"RequestedListItemId\"/>");
		stringBuilder.Append("<Value Type=\"Guid\">" + requestedListItemId.ToString() + "</Value>");
		stringBuilder.Append("</Eq>");
		stringBuilder.Append("</And>");
		stringBuilder.Append("<Eq>");
		stringBuilder.Append("<FieldRef Name=\"Status\"/>");
		stringBuilder.Append("<Value Type=\"Integer\">" + invitationStatus + "</Value>");
		stringBuilder.Append("</Eq>");
		stringBuilder.Append("</And>");
		stringBuilder.Append("<Gt>");
		stringBuilder.Append("<FieldRef Name=\"Expires\"/>");
		stringBuilder.Append("<Value Type=\"DateTime\">" + expirationDate.ToString("o") + "</Value>");
		stringBuilder.Append("</Gt>");
		stringBuilder.Append("</And>");
		stringBuilder.Append("</Where>");
		string text = stringBuilder.ToString();
		ULS.SendTraceTag(18720011u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "GenerateSharingInvitationQueryString: Generated query string[{0}]", text);
		return text;
	}

	internal static string GenerateSharingInvitationQueryString(Guid requestedWebId, Guid requestedListItemId, int invitationStatus)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Where>");
		stringBuilder.Append("<And>");
		stringBuilder.Append("<And>");
		stringBuilder.Append("<Eq>");
		stringBuilder.Append("<FieldRef Name=\"RequestedWebId\"/>");
		stringBuilder.Append("<Value Type=\"Guid\">" + requestedWebId.ToString() + "</Value>");
		stringBuilder.Append("</Eq>");
		stringBuilder.Append("<Eq>");
		stringBuilder.Append("<FieldRef Name=\"RequestedListItemId\"/>");
		stringBuilder.Append("<Value Type=\"Guid\">" + requestedListItemId.ToString() + "</Value>");
		stringBuilder.Append("</Eq>");
		stringBuilder.Append("</And>");
		stringBuilder.Append("<Eq>");
		stringBuilder.Append("<FieldRef Name=\"Status\"/>");
		stringBuilder.Append("<Value Type=\"Integer\">" + invitationStatus + "</Value>");
		stringBuilder.Append("</Eq>");
		stringBuilder.Append("</And>");
		stringBuilder.Append("</Where>");
		string text = stringBuilder.ToString();
		ULS.SendTraceTag(18720012u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "GenerateSharingInvitationQueryString: Generated query string[{0}]", text);
		return text;
	}

	internal static string GenerateSharingInvitationQueryString(Guid requestedWebId, Guid requestedListItemId)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Where>");
		stringBuilder.Append("<And>");
		stringBuilder.Append("<Eq>");
		stringBuilder.Append("<FieldRef Name=\"RequestedWebId\"/>");
		stringBuilder.Append("<Value Type=\"Guid\">" + requestedWebId.ToString() + "</Value>");
		stringBuilder.Append("</Eq>");
		stringBuilder.Append("<Eq>");
		stringBuilder.Append("<FieldRef Name=\"RequestedListItemId\"/>");
		stringBuilder.Append("<Value Type=\"Guid\">" + requestedListItemId.ToString() + "</Value>");
		stringBuilder.Append("</Eq>");
		stringBuilder.Append("</And>");
		stringBuilder.Append("</Where>");
		string text = stringBuilder.ToString();
		ULS.SendTraceTag(18720013u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "GenerateSharingInvitationQueryString: Generated query string[{0}]", text);
		return text;
	}
}
