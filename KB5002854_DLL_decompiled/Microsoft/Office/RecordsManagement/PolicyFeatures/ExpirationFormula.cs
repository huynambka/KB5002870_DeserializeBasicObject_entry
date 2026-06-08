using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Preservation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ExpirationFormula : IExpirationFormula
{
	public DateTime? ComputeExpireDate(SPListItem item, XmlNode parametersData)
	{
		if (item == null || parametersData == null)
		{
			throw new ArgumentException();
		}
		string innerText = parametersData.SelectSingleNode("property").InnerText;
		int num = int.Parse(parametersData.SelectSingleNode("number").InnerText, CultureInfo.InvariantCulture);
		string innerText2 = parametersData.SelectSingleNode("period").InnerText;
		DateTime? dateTime = null;
		object obj = null;
		try
		{
			obj = ((SPItem)item)[innerText];
			if (PreservationUtility.ShouldSetPreservationDatePreserved() && obj == null && string.Compare(innerText, DlcFieldInternalNames.PreservationDatePreserved, StringComparison.OrdinalIgnoreCase) == 0)
			{
				obj = DateTime.Now;
			}
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1718956388u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Error computing the expiration date for item {0} because the field {1} does not exist, fall back to use field Id.", item, innerText);
			XmlNode xmlNode = parametersData.SelectSingleNode("propertyId");
			if (xmlNode == null)
			{
				throw;
			}
			string innerText3 = xmlNode.InnerText;
			try
			{
				obj = item[new Guid(innerText3)];
			}
			catch (FormatException ex2)
			{
				ULS.SendTraceTag(1718956389u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Error computing the expiration date for item {0} because the property ID {1} is invalid. Exception: {2}", item, innerText3, ex2.Message);
				throw;
			}
			catch (ArgumentException ex3)
			{
				ULS.SendTraceTag(1718956390u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Error computing the expiration date for item {0} because the property with ID {1} does not exist. Exception: {2}", item, innerText3, ex3.Message);
				throw;
			}
		}
		if (obj == null)
		{
			return null;
		}
		DateTime dateTime2 = (DateTime)obj;
		switch (innerText2)
		{
		case "days":
			dateTime = dateTime2.AddDays(num);
			break;
		case "months":
			dateTime = dateTime2.AddMonths(num);
			break;
		case "years":
			dateTime = dateTime2.AddYears(num);
			break;
		default:
			ULSEvent.eventDlcPolExpFmlaCorruptBadPeriod_ss.Send(item.Web.Url + "/" + item.Url, innerText2);
			return null;
		}
		return dateTime;
	}
}
