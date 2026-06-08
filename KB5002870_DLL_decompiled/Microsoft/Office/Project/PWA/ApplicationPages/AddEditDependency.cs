using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Web.Services.Protocols;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

internal class AddEditDependency : PJServerCallBack
{
	private Guid dependencyUid;

	private Guid mainProjectUid = Guid.Empty;

	private OptimizerDependencyDataSet dependenciesDS;

	private bool create;

	protected void ExtractFormValues()
	{
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			create = GetInputAsBoolean("idIsAdding");
			string inputAsString = GetInputAsString("idDependencyUid");
			string inputAsString2 = GetInputAsString("idXmlDependency");
			string inputAsString3 = GetInputAsString("idXmlDependencyDetails");
			string inputAsString4 = GetInputAsString("idDependencyName");
			string inputAsString5 = GetInputAsString("idDependencyDescription");
			string text = GetInputAsString("idDependencyAddedProjectUids");
			string text2 = GetInputAsString("idDependencyDeletedProjectUids");
			int inputAsInt = GetInputAsInt("idDependencyType");
			string inputAsString6 = GetInputAsString("idMainProjectUid");
			if (inputAsString6.Length > 0)
			{
				mainProjectUid = new Guid(inputAsString6);
			}
			dependenciesDS = new OptimizerDependencyDataSet();
			if (inputAsString2.Length > 0)
			{
				using StringReader reader = new StringReader(inputAsString2);
				dependenciesDS.OptimizerDependencies.ReadXml(reader);
				dependenciesDS.OptimizerDependencies.AcceptChanges();
			}
			if (inputAsString3.Length > 0)
			{
				using StringReader reader2 = new StringReader(inputAsString3);
				dependenciesDS.OptimizerDependencyDetails.ReadXml(reader2);
				dependenciesDS.OptimizerDependencyDetails.AcceptChanges();
			}
			if (create)
			{
				dependencyUid = PSUtility.NewSequentialUid();
				OptimizerDependencyDataSet.OptimizerDependenciesRow optimizerDependenciesRow = dependenciesDS.OptimizerDependencies.NewOptimizerDependenciesRow();
				optimizerDependenciesRow.DEPENDENCY_UID = dependencyUid;
				optimizerDependenciesRow.DEPENDENCY_NAME = inputAsString4;
				optimizerDependenciesRow.DEPENDENCY_DESCRIPTION = inputAsString5;
				optimizerDependenciesRow.DEPENDENCY_TYPE = inputAsInt;
				dependenciesDS.OptimizerDependencies.AddOptimizerDependenciesRow(optimizerDependenciesRow);
				if (!Guid.Empty.Equals(mainProjectUid))
				{
					OptimizerDependencyDataSet.OptimizerDependencyDetailsRow optimizerDependencyDetailsRow = dependenciesDS.OptimizerDependencyDetails.NewOptimizerDependencyDetailsRow();
					optimizerDependencyDetailsRow.DEPENDENCY_UID = dependencyUid;
					optimizerDependencyDetailsRow.PROJ_UID = mainProjectUid;
					optimizerDependencyDetailsRow.POSITION = 0;
					dependenciesDS.OptimizerDependencyDetails.AddOptimizerDependencyDetailsRow(optimizerDependencyDetailsRow);
				}
				if (text.Length > 0)
				{
					string[] array = text.Split(',');
					for (int i = 0; i < array.Length; i++)
					{
						OptimizerDependencyDataSet.OptimizerDependencyDetailsRow optimizerDependencyDetailsRow2 = dependenciesDS.OptimizerDependencyDetails.NewOptimizerDependencyDetailsRow();
						optimizerDependencyDetailsRow2.DEPENDENCY_UID = dependencyUid;
						optimizerDependencyDetailsRow2.PROJ_UID = new Guid(array[i]);
						optimizerDependencyDetailsRow2.POSITION = 1;
						dependenciesDS.OptimizerDependencyDetails.AddOptimizerDependencyDetailsRow(optimizerDependencyDetailsRow2);
					}
				}
				return;
			}
			dependencyUid = new Guid(inputAsString);
			OptimizerDependencyDataSet.OptimizerDependenciesRow optimizerDependenciesRow2 = dependenciesDS.OptimizerDependencies.FindByDEPENDENCY_UID(dependencyUid);
			optimizerDependenciesRow2.DEPENDENCY_NAME = inputAsString4;
			optimizerDependenciesRow2.DEPENDENCY_DESCRIPTION = inputAsString5;
			if (!Guid.Empty.Equals(mainProjectUid))
			{
				OptimizerDependencyDataSet.OptimizerDependencyDetailsRow optimizerDependencyDetailsRow3 = dependenciesDS.OptimizerDependencyDetails.FindByDEPENDENCY_UIDPROJ_UID(dependencyUid, mainProjectUid);
				if (optimizerDependencyDetailsRow3 != null)
				{
					optimizerDependencyDetailsRow3.POSITION = 0;
				}
				else
				{
					optimizerDependencyDetailsRow3 = dependenciesDS.OptimizerDependencyDetails.NewOptimizerDependencyDetailsRow();
					optimizerDependencyDetailsRow3.DEPENDENCY_UID = dependencyUid;
					optimizerDependencyDetailsRow3.PROJ_UID = mainProjectUid;
					optimizerDependencyDetailsRow3.POSITION = 0;
					dependenciesDS.OptimizerDependencyDetails.AddOptimizerDependencyDetailsRow(optimizerDependencyDetailsRow3);
				}
				text = text.Replace(",,", ",").Replace(mainProjectUid.ToString(), "");
				text2 = text2.Replace(",,", ",").Replace(mainProjectUid.ToString(), "");
			}
			if (text.Length > 0)
			{
				string[] array2 = text.Split(',');
				for (int j = 0; j < array2.Length; j++)
				{
					OptimizerDependencyDataSet.OptimizerDependencyDetailsRow optimizerDependencyDetailsRow4 = dependenciesDS.OptimizerDependencyDetails.FindByDEPENDENCY_UIDPROJ_UID(dependencyUid, new Guid(array2[j]));
					if (optimizerDependencyDetailsRow4 == null)
					{
						optimizerDependencyDetailsRow4 = dependenciesDS.OptimizerDependencyDetails.NewOptimizerDependencyDetailsRow();
						optimizerDependencyDetailsRow4.DEPENDENCY_UID = dependencyUid;
						optimizerDependencyDetailsRow4.PROJ_UID = new Guid(array2[j]);
						optimizerDependencyDetailsRow4.POSITION = 1;
						dependenciesDS.OptimizerDependencyDetails.AddOptimizerDependencyDetailsRow(optimizerDependencyDetailsRow4);
					}
				}
			}
			if (text2.Length > 0)
			{
				string[] array3 = text2.Split(',');
				for (int k = 0; k < array3.Length; k++)
				{
					dependenciesDS.OptimizerDependencyDetails.FindByDEPENDENCY_UIDPROJ_UID(dependencyUid, new Guid(array3[k]))?.Delete();
				}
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
			base.PjContext.TryPSITag(1836375u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
			{
				if (create)
				{
					psi.PortfolioAnalysesWebService.CreateDependency(dependenciesDS);
				}
				else
				{
					psi.PortfolioAnalysesWebService.UpdateDependency(dependenciesDS);
				}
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
