using System;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Calendars;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Resources;
using Microsoft.Office.Project.DataEdit.SummaryResourceAssignments;
using Microsoft.Office.Project.DataEdit.Tasks;

namespace Microsoft.Office.Project.SvrDataEdit;

internal class SvrDataEdit : ISvrEdit
{
	private ISvrDataAccess m_dataAccess;

	private SvrDoc m_global;

	public SvrDataEdit(ISvrDataAccess svrDataAccess)
	{
		if (svrDataAccess == null)
		{
			throw new ArgumentException("No data access");
		}
		m_dataAccess = svrDataAccess;
		Guid globalDocGuid = svrDataAccess.GetGlobalDocGuid();
		if (globalDocGuid != WinConst.s_bad_guid)
		{
			m_global = new SvrDoc(globalDocGuid, m_dataAccess, null);
		}
	}

	public ISvrDocEdit InitSvrEditForDoc(Guid docGuid)
	{
		return InitSvrEditForDoc(docGuid, useProjectResources: true);
	}

	public ISvrDocEdit InitSvrEditForDoc(Guid docGuid, bool useProjectResources, IProjData projData = null)
	{
		SvrDoc svrDoc = new SvrDoc(docGuid, m_dataAccess, m_global, useProjectResources, projData);
		if (svrDoc.initStatus() != 0)
		{
			svrDoc = null;
		}
		return svrDoc;
	}

	public double GetAvailability(Guid rscGuid, DateTime dtStart, DateTime dtEnd)
	{
		try
		{
			Guid[] rscGuids = new Guid[1] { rscGuid };
			ResourcePool resourcePool = new ResourcePool(SRADoc.serverSRAProjGuid, m_dataAccess, m_global);
			RscCntr rscCntr = new RscCntr(resourcePool, m_global);
			ServerLevelSRACntr serverLevelSRACntr = new ServerLevelSRACntr(resourcePool, m_global);
			resourcePool.SetContainers(new TaskCntr(resourcePool, m_global), rscCntr, new CalCntr(resourcePool, m_global), serverLevelSRACntr);
			resourcePool.GetCalCntr().DefaultCalendar = m_global.GetCalCntr().DefaultCalendar;
			SRADoc.LoadResources(resourcePool, rscGuids);
			serverLevelSRACntr.LoadSRA(rscGuid);
			RscNode rscNode = rscCntr.GetRscNode(rscGuid);
			double result = 0.0;
			if (rscNode != null)
			{
				result = rscCntr.GetAvailableHours(rscNode, dtStart, dtEnd);
			}
			return result;
		}
		catch (Exception)
		{
			return 0.0;
		}
	}

	public double[] GetAvailabilityForResources(Guid[] rscGuidArray, DateTime dtStart, DateTime dtEnd, bool includeProposedBookings)
	{
		try
		{
			ResourcePool resourcePool = new ResourcePool(SRADoc.serverSRAProjGuid, m_dataAccess, m_global);
			RscCntr rscCntr = new RscCntr(resourcePool, m_global);
			if (includeProposedBookings)
			{
				ServerLevelSRACntr serverLevelSRACntr = new ServerLevelSRACntr(resourcePool, m_global);
				resourcePool.SetContainers(new TaskCntr(resourcePool, m_global), rscCntr, new CalCntr(resourcePool, m_global), serverLevelSRACntr);
				resourcePool.GetCalCntr().DefaultCalendar = m_global.GetCalCntr().DefaultCalendar;
				SRADoc.LoadResources(resourcePool, rscGuidArray);
				serverLevelSRACntr.LoadSRA(rscGuidArray);
			}
			else
			{
				ProjectLevelSRACntr projectLevelSRACntr = new ProjectLevelSRACntr(resourcePool, m_global);
				resourcePool.SetContainers(new TaskCntr(resourcePool, m_global), rscCntr, new CalCntr(resourcePool, m_global), projectLevelSRACntr);
				resourcePool.GetCalCntr().DefaultCalendar = m_global.GetCalCntr().DefaultCalendar;
				SRADoc.LoadResources(resourcePool, rscGuidArray);
				for (int i = 0; i < rscGuidArray.Length; i++)
				{
					projectLevelSRACntr.LoadAllProjectLevelSRAs(rscGuidArray[i], includeProposedBookings: false, loadResources: true);
				}
			}
			double[] array = new double[rscGuidArray.Length];
			for (int j = 0; j < rscGuidArray.Length; j++)
			{
				RscNode rscNode = rscCntr.GetRscNode(rscGuidArray[j]);
				if (rscNode != null)
				{
					array[j] = rscCntr.GetAvailableHours(rscNode, dtStart, dtEnd);
				}
				else
				{
					array[j] = 0.0;
				}
			}
			return array;
		}
		catch (Exception)
		{
			return null;
		}
	}
}
