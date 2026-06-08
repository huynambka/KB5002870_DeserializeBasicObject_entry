using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Web.Services.Protocols;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

internal class PrioritizationPropertiesCallBack : PJServerCallBack
{
	private Guid prioritizationUid = Guid.Empty;

	private DriverPrioritizationDataSet dsDriversPrioritization;

	private bool editMode;

	protected void ExtractFormValues()
	{
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			string inputAsString = GetInputAsString("idPrioritizationUid");
			string inputAsString2 = GetInputAsString("idName");
			string inputAsString3 = GetInputAsString("idDescription");
			string inputAsString4 = GetInputAsString("idDriverUids");
			string inputAsString5 = GetInputAsString("idXmlPrioritization");
			string inputAsString6 = GetInputAsString("idXmlPrioritizationEntities");
			string inputAsString7 = GetInputAsString("idXmlDriverRelations");
			bool flag = Convert.ToBoolean(GetInputAsString("isLocked"), CultureInfo.InvariantCulture);
			bool pRIORITIZATION_IS_MANUAL = Convert.ToBoolean(GetInputAsString("idIsManualPrioritization"), CultureInfo.InvariantCulture);
			Guid inputAsGuid = GetInputAsGuid("idDepartmentUid");
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			if (inputAsString2.Length == 0)
			{
				throw new SPException(PJUtility.GetLocalizedString("OPTIMIZER_PRIORITIZATION_PRIORITIZATION_NAME_VALIDATOR_ERROR_MESSAGE"));
			}
			prioritizationUid = ((inputAsString.Length == 0 || inputAsString5.Length == 0) ? Guid.Empty : new Guid(inputAsString));
			editMode = prioritizationUid != Guid.Empty;
			dsDriversPrioritization = new DriverPrioritizationDataSet();
			if (editMode)
			{
				using (StringReader reader = new StringReader(inputAsString5))
				{
					dsDriversPrioritization.Prioritization.ReadXml(reader);
					dsDriversPrioritization.Prioritization.AcceptChanges();
				}
				if (inputAsString6.Length > 0)
				{
					using StringReader reader2 = new StringReader(inputAsString6);
					dsDriversPrioritization.PrioritizationEntries.ReadXml(reader2);
					dsDriversPrioritization.PrioritizationEntries.AcceptChanges();
				}
				if (inputAsString7.Length > 0)
				{
					using StringReader reader3 = new StringReader(inputAsString7);
					dsDriversPrioritization.DriverRelations.ReadXml(reader3);
					dsDriversPrioritization.DriverRelations.AcceptChanges();
				}
			}
			if (editMode)
			{
				DriverPrioritizationDataSet.PrioritizationRow prioritizationRow = dsDriversPrioritization.Prioritization.FindByPRIORITIZATION_UID(prioritizationUid);
				if (prioritizationRow == null)
				{
					throw new ProjectServerUnauthorizedAccessException();
				}
				prioritizationRow.PRIORITIZATION_NAME = inputAsString2;
				prioritizationRow.PRIORITIZATION_DESCRIPTION = inputAsString3;
				if (inputAsGuid != Guid.Empty)
				{
					prioritizationRow.DEPARTMENT_UID = inputAsGuid;
				}
				else
				{
					prioritizationRow.SetDEPARTMENT_UIDNull();
				}
			}
			else
			{
				prioritizationUid = PSUtility.NewSequentialUid();
				DriverPrioritizationDataSet.PrioritizationRow prioritizationRow2 = dsDriversPrioritization.Prioritization.NewPrioritizationRow();
				prioritizationRow2.PRIORITIZATION_NAME = inputAsString2.Trim();
				prioritizationRow2.PRIORITIZATION_DESCRIPTION = inputAsString3.Trim();
				prioritizationRow2.PRIORITIZATION_UID = prioritizationUid;
				prioritizationRow2.PRIORITIZATION_IS_MANUAL = pRIORITIZATION_IS_MANUAL;
				prioritizationRow2.RELATIVE_IMPORTANCE_CF_UID = CustomField.RELATIVE_IMPORTANCE_MD_PROP_UID;
				if (inputAsGuid != Guid.Empty)
				{
					prioritizationRow2.DEPARTMENT_UID = inputAsGuid;
				}
				dsDriversPrioritization.Prioritization.AddPrioritizationRow(prioritizationRow2);
			}
			string[] array = inputAsString4.Split(',');
			List<string> list3 = new List<string>(array);
			string[] array2 = array;
			foreach (string text in array2)
			{
				Guid dRIVER_UID = new Guid(text);
				DriverPrioritizationDataSet.PrioritizationEntriesRow prioritizationEntriesRow = dsDriversPrioritization.PrioritizationEntries.FindByPRIORITIZATION_UIDDRIVER_UID(prioritizationUid, dRIVER_UID);
				if (prioritizationEntriesRow == null)
				{
					list.Add(text);
				}
			}
			foreach (DriverPrioritizationDataSet.PrioritizationEntriesRow prioritizationEntry in dsDriversPrioritization.PrioritizationEntries)
			{
				string item = prioritizationEntry.DRIVER_UID.ToString();
				if (!list3.Contains(item))
				{
					list2.Add(item);
				}
			}
			if (!flag && list.Count > 0)
			{
				foreach (string item2 in list)
				{
					Guid dRIVER_UID2 = new Guid(item2);
					DriverPrioritizationDataSet.PrioritizationEntriesRow prioritizationEntriesRow3 = dsDriversPrioritization.PrioritizationEntries.FindByPRIORITIZATION_UIDDRIVER_UID(prioritizationUid, dRIVER_UID2);
					if (prioritizationEntriesRow3 == null)
					{
						DriverPrioritizationDataSet.PrioritizationEntriesRow prioritizationEntriesRow4 = dsDriversPrioritization.PrioritizationEntries.NewPrioritizationEntriesRow();
						prioritizationEntriesRow4.DRIVER_UID = new Guid(item2);
						prioritizationEntriesRow4.PRIORITIZATION_UID = prioritizationUid;
						dsDriversPrioritization.PrioritizationEntries.AddPrioritizationEntriesRow(prioritizationEntriesRow4);
					}
				}
			}
			if (flag || list2.Count <= 0)
			{
				return;
			}
			foreach (string item3 in list2)
			{
				Guid dRIVER_UID3 = new Guid(item3);
				DriverPrioritizationDataSet.PrioritizationEntriesRow prioritizationEntriesRow5 = dsDriversPrioritization.PrioritizationEntries.FindByPRIORITIZATION_UIDDRIVER_UID(prioritizationUid, dRIVER_UID3);
				DriverPrioritizationDataSet.DriverRelationsRow[] array3 = (DriverPrioritizationDataSet.DriverRelationsRow[])dsDriversPrioritization.DriverRelations.Select("DRIVER1_UID = '" + dRIVER_UID3.ToString() + "' OR DRIVER2_UID= '" + dRIVER_UID3.ToString() + "'");
				DriverPrioritizationDataSet.DriverRelationsRow[] array4 = array3;
				foreach (DriverPrioritizationDataSet.DriverRelationsRow driverRelationsRow in array4)
				{
					driverRelationsRow.Delete();
				}
				prioritizationEntriesRow5.Delete();
			}
		}
		catch (Exception)
		{
			throw new SPException(PJUtility.GetLocalizedString("GENERAL_ERROR_INVALID_FORM_DATA"));
		}
	}

	protected override void ProcessRequest()
	{
		try
		{
			ExtractFormValues();
			PerformPSIAction();
		}
		catch (SoapException e)
		{
			AppendErrorList(new PSClientError(e).GetAllErrors());
		}
		catch
		{
			AppendErrorList("-1");
		}
	}

	private void PerformPSIAction()
	{
		try
		{
			base.PjContext.TryPSITag(1446233u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
			{
				if (editMode)
				{
					dsDriversPrioritization = psi.DriverWebService.UpdatePrioritization(dsDriversPrioritization);
				}
				else
				{
					dsDriversPrioritization = psi.DriverWebService.CreatePrioritization(dsDriversPrioritization);
				}
				using (StringWriter stringWriter = new StringWriter(Thread.CurrentThread.CurrentCulture))
				{
					dsDriversPrioritization.Prioritization.WriteXml(stringWriter);
					SetData("idXmlPrioritization", stringWriter.ToString().Replace("xml:space=\"preserve\"", ""));
				}
				using (StringWriter stringWriter2 = new StringWriter(Thread.CurrentThread.CurrentCulture))
				{
					dsDriversPrioritization.PrioritizationEntries.WriteXml(stringWriter2);
					SetData("idXmlPrioritizationEntities", stringWriter2.ToString().Replace("xml:space=\"preserve\"", ""));
				}
				using (StringWriter stringWriter3 = new StringWriter(Thread.CurrentThread.CurrentCulture))
				{
					dsDriversPrioritization.DriverRelations.WriteXml(stringWriter3);
					SetData("idXmlDriverRelations", stringWriter3.ToString().Replace("xml:space=\"preserve\"", ""));
				}
				SetData("prioritizationUid", prioritizationUid.ToString());
			}, delegate(PSI psi, PSClientError err)
			{
				List<PSErrorInfo> list = new List<PSErrorInfo>(err.GetAllErrors());
				AppendErrorList(list.ToArray());
			}, () => false);
		}
		catch
		{
			AppendErrorList("-1");
		}
	}
}
