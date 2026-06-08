using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class RatingsUtility
{
	public static void EnsureRatingsFieldsForList(SPList list)
	{
		//IL_017a: Expected O, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		SPFieldCollection fields = list.Fields;
		SPFieldCollection availableFields = list.ParentWeb.AvailableFields;
		SPField val = null;
		SPField val2 = null;
		if (!fields.Contains(FieldId.AverageRatings))
		{
			val = availableFields[FieldId.AverageRatings];
			list.Fields.AddFieldAsXml(val.SchemaXmlWithResourceTokens, true, (SPAddFieldOptions)28);
		}
		if (!fields.Contains(FieldId.RatingsCount) && availableFields.Contains(FieldId.RatingsCount))
		{
			val2 = availableFields[FieldId.RatingsCount];
			list.Fields.AddFieldAsXml(val2.SchemaXmlWithResourceTokens, false, (SPAddFieldOptions)12);
		}
		list.Update();
		SPFieldLink val3 = null;
		SPFieldLink val4 = null;
		if (val != null)
		{
			val3 = new SPFieldLink(val);
		}
		if (val2 != null)
		{
			val4 = new SPFieldLink(val2);
		}
		for (int i = 0; i < ((SPBaseCollection)list.ContentTypes).Count; i = checked(i + 1))
		{
			SPContentType val5 = list.ContentTypes[i];
			if (val5 == null || val5.Sealed)
			{
				continue;
			}
			try
			{
				bool readOnly = val5.ReadOnly;
				if (readOnly)
				{
					val5.ReadOnly = false;
					val5.Update();
				}
				try
				{
					bool flag = false;
					if (val3 != null && val5.FieldLinks[val3.Id] == null)
					{
						val5.FieldLinks.Add(val3);
						flag = true;
					}
					if (val4 != null && val5.FieldLinks[val4.Id] == null)
					{
						val5.FieldLinks.Add(val4);
						flag = true;
					}
					if (flag)
					{
						val5.Update();
					}
				}
				finally
				{
					if (val5.ReadOnly != readOnly)
					{
						val5.ReadOnly = readOnly;
						val5.Update();
					}
				}
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(2462613u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Adding Ratings fields to content type [{0}] failed: {1}", val5.Name, ((Exception)(object)ex2).Message);
			}
		}
	}
}
