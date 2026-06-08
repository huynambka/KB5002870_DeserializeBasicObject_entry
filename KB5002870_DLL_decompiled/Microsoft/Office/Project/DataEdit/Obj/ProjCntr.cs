using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Assignments;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Docs;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Engagements;
using Microsoft.Office.Project.DataEdit.Links;
using Microsoft.Office.Project.DataEdit.Resources;
using Microsoft.Office.Project.DataEdit.Tasks;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Obj;

[Serializable]
internal class ProjCntr
{
	private HelemTable m_projHelem;

	private SvrDoc m_doc;

	private SvrDoc m_global;

	private int m_cProps;

	private int m_celems;

	private uint m_cntrType;

	private ProjProperty[] m_projProps;

	private ProjPidComparer m_pidComparer;

	private bool m_fCntrDirty;

	private Dictionary<Guid, string> m_customFieldNames;

	private Dictionary<Guid, CustomField.LocalType> m_customFieldTypes;

	private static HashSet<uint> NullableStringProperties = new HashSet<uint>(new List<uint> { 184549446u, 184549444u, 184549445u, 436207618u });

	public SvrDoc doc
	{
		get
		{
			return m_doc;
		}
		set
		{
			m_doc = doc;
		}
	}

	public ProjCntr(SvrDoc doc, SvrDoc global, ProjProperty[] props, int cProps, uint cntrType)
	{
		m_doc = doc;
		m_global = global;
		m_projProps = props;
		m_projHelem = new HelemTable(props.GetLength(0));
		m_cntrType = cntrType;
		m_cProps = cProps;
		m_pidComparer = new ProjPidComparer();
		Array.Sort(m_projProps);
		m_customFieldNames = new Dictionary<Guid, string>();
		m_customFieldTypes = new Dictionary<Guid, CustomField.LocalType>();
	}

	public int NumHelems()
	{
		return m_celems;
	}

	public ProjHelem GetHelem(int indx)
	{
		return m_projHelem[indx];
	}

	public virtual void SetNodeDirty(ProjNode projNode, bool fDirty)
	{
		projNode.fNodeDirty = fDirty;
		m_fCntrDirty |= fDirty;
	}

	public virtual bool IsCntrDirty()
	{
		return m_fCntrDirty;
	}

	public virtual bool IsNodeDirty(ProjNode projNode)
	{
		return projNode.fNodeDirty;
	}

	public virtual int AddElement(int indx, ProjHelem helem)
	{
		int result;
		if (indx != -1)
		{
			m_projHelem.AddHelem(indx, fdeleted: false, helem);
			result = indx;
		}
		else
		{
			int num = m_projHelem.NumHelems();
			m_projHelem.AddHelem(num, fdeleted: false, helem);
			result = num;
		}
		m_celems = m_projHelem.NumHelems();
		return result;
	}

	public virtual int DeleteElement(Guid guid)
	{
		return m_projHelem.Delete(guid);
	}

	public void DeleteAll()
	{
		for (int i = 0; i < NumHelems(); i++)
		{
			ProjNode node = GetHelem(i).node;
			if (!node.fdeleted)
			{
				DeleteElement(node.guid);
			}
		}
	}

	public int DeleteCustomFieldData(Guid guid, Guid propertyID, bool isMultiValue, Guid codeValue)
	{
		int result = 0;
		ProjNode projNode = FindProjNode(guid);
		if (projNode.CustomFieldValues.ContainsKey(propertyID))
		{
			projNode.CustomFieldDirty[propertyID] = true;
			if (projNode.CustomFieldValues[propertyID] is List<LookupTableValueData> list && isMultiValue)
			{
				int num = -1;
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i].LTGuid.Equals(codeValue))
					{
						num = i;
						break;
					}
				}
				if (num != -1)
				{
					list.RemoveAt(num);
				}
			}
			else
			{
				projNode.CustomFieldValues[propertyID] = null;
			}
			projNode.fNodeDirty = true;
		}
		else
		{
			result = -1;
		}
		return result;
	}

	public int GetIndex(Guid guid)
	{
		return m_projHelem.GetIndex(guid);
	}

	public int SetProjNode(Guid guid, ProjNode node)
	{
		int result = 0;
		int index = GetIndex(guid);
		if (index != -1)
		{
			m_projHelem[index].node = node;
		}
		else
		{
			result = 134217734;
		}
		return result;
	}

	public ProjNode FindProjNode(Guid guid)
	{
		int index = GetIndex(guid);
		if (index != -1)
		{
			return m_projHelem[index].node;
		}
		return null;
	}

	public bool HasGuid(Guid guid)
	{
		bool result = false;
		int num = -1;
		num = m_projHelem.GetIndex(guid);
		if (num == -1)
		{
			result = true;
		}
		return result;
	}

	public Guid GetGuid(int indx)
	{
		return m_projHelem.GetGuid(indx);
	}

	public ProjProperty GetPropInfo(int indx)
	{
		if (indx < m_projProps.GetLength(0))
		{
			return m_projProps[indx];
		}
		return null;
	}

	public ProjProperty GetPropInfoPid(uint pid)
	{
		int num = Array.BinarySearch(m_projProps, pid, m_pidComparer);
		if (num >= 0)
		{
			return m_projProps[num];
		}
		return null;
	}

	public void ClearHelemDirty(Guid guid)
	{
		m_projHelem.SetColDirty(guid, uint.MaxValue, fdirty: false);
	}

	public void ClearAllHelemDirty()
	{
		m_fCntrDirty = false;
		int num = NumHelems();
		for (int i = 0; i < num; i++)
		{
			Guid guid = GetGuid(i);
			if (guid != Guid.Empty)
			{
				ClearHelemDirty(guid);
			}
			GetHelem(i).node.fnew = false;
			GetHelem(i).node.fdeleted = false;
		}
	}

	public bool IsHelemDirty(Guid guid)
	{
		bool result = false;
		if (IsColDirty(guid, uint.MaxValue))
		{
			result = true;
		}
		return result;
	}

	public void SetColDirty(Guid guid, uint iprop, bool fdirty)
	{
		m_projHelem.SetColDirty(guid, iprop, fdirty);
	}

	public bool IsColDirty(Guid guid, uint indx)
	{
		return m_projHelem.IsColDirty(guid, indx);
	}

	public bool IsPropDirty(Guid guid, uint pid)
	{
		uint num = (uint)Array.BinarySearch(m_projProps, pid, m_pidComparer);
		if (num >= 0)
		{
			return m_projHelem.IsColDirty(guid, num);
		}
		return false;
	}

	public uint[] GetAllPropertiesChanged(Guid guid)
	{
		int num = NumProps();
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			if (m_projProps[i] != null && IsColDirty(guid, m_projProps[i].id))
			{
				num2++;
			}
		}
		uint[] array = new uint[num2];
		num2 = 0;
		for (int i = 0; i < num; i++)
		{
			if (m_projProps[i] != null && IsColDirty(guid, m_projProps[i].id))
			{
				array[num2++] = m_projProps[i].pid;
			}
		}
		return array;
	}

	public ChangeLog GetChangeLog(Guid guid)
	{
		ProjNode projNode = FindProjNode(guid);
		ChangeLog result = null;
		if (projNode != null)
		{
			result = projNode.ChangeLog;
		}
		return result;
	}

	public void ClearChangeLog(Guid guid)
	{
		ProjNode projNode = FindProjNode(guid);
		if (projNode != null)
		{
			ULS.ShipAssertTag(926316653u, ULSCat.msoulscat_PS_ProjectOperations, projNode.ChangeLog != null);
			projNode.ChangeLog.Clear();
		}
	}

	public void ClearAllChangeLogs()
	{
		for (int i = 0; i < NumHelems(); i++)
		{
			ProjNode node = GetHelem(i).node;
			ULS.ShipAssertTag(926316654u, ULSCat.msoulscat_PS_ProjectOperations, node != null);
			ULS.ShipAssertTag(926316655u, ULSCat.msoulscat_PS_ProjectOperations, node.ChangeLog != null);
			node.ChangeLog.Clear();
		}
	}

	public void SetColDirty(Guid guid, uint[] rgiprop, bool fdirty)
	{
		m_projHelem.SetColDirty(guid, rgiprop, fdirty);
	}

	public int NumProps()
	{
		return m_cProps;
	}

	public int LoadGuid(Guid guid)
	{
		return 0;
	}

	public int SaveGuid(Guid guid)
	{
		return 0;
	}

	public static int GetType(uint pid)
	{
		long num = (uint)((int)pid & -16777216);
		int result = -1;
		switch (num)
		{
		case 218103808L:
			result = 4;
			break;
		case 201326592L:
			result = 2;
			break;
		case 251658240L:
			result = 3;
			break;
		case 184549376L:
			result = 1;
			break;
		case 234881024L:
			result = 6;
			break;
		case 33554432L:
			result = 7;
			break;
		case 436207616L:
			result = 8;
			break;
		}
		return result;
	}

	public int SetData(Guid guid, uint pid, object obj)
	{
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a32: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_06df: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1123: Unknown result type (might be due to invalid IL or missing references)
		//IL_1127: Unknown result type (might be due to invalid IL or missing references)
		//IL_1133: Unknown result type (might be due to invalid IL or missing references)
		//IL_1135: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c5: Unknown result type (might be due to invalid IL or missing references)
		int type = GetType(pid);
		int num = 0;
		int type2 = GetType(m_cntrType);
		ProjProperty projProperty = null;
		if (type != type2)
		{
			return 134217731;
		}
		if (!HasGuid(guid))
		{
			num = LoadGuid(guid);
			if (num != 0)
			{
				return 134217729;
			}
		}
		projProperty = GetPropInfoPid(pid);
		if (projProperty == null)
		{
			return 134217730;
		}
		switch (projProperty.type)
		{
		case 1u:
		case 2u:
		case 11u:
			if (obj is int num6)
			{
				double num7 = num6;
				obj = num7;
			}
			if (!(obj is double))
			{
				num = 134217733;
			}
			else if (projProperty.type == 2)
			{
				double num8 = (double)obj;
				if (num8 < 0.0 || num8 > 99999999999999.0)
				{
					num = 134217750;
				}
			}
			else if (projProperty.type == 1)
			{
				double num9 = (double)obj;
				if (num9 < -99999999999999.0 || num9 > 99999999999999.0)
				{
					num = 134217747;
				}
			}
			else
			{
				double pct = (double)obj;
				if (!CommonFunc.EnsureValidPctComplete(ref pct))
				{
					switch (projProperty.pid)
					{
					case 184549411u:
					case 251658274u:
						num = 134217752;
						break;
					case 184549410u:
						num = 134217751;
						break;
					case 184549412u:
						num = 134217753;
						break;
					}
				}
			}
			if (projProperty.pid == 251658274 || projProperty.pid == 184549411 || projProperty.pid == 184549410)
			{
				double num10 = (double)obj;
				int num11 = (int)(num10 + 0.5);
				num10 = num11;
				obj = num10;
			}
			break;
		case 3u:
			if (obj is int || obj is double)
			{
				int num12 = Convert.ToInt32(obj, CultureInfo.InvariantCulture);
				if (num12 < 0 || (long)num12 > 873100800L)
				{
					num = 134217749;
				}
				obj = (object)new RelTime(num12);
			}
			if (!(obj is RelTime))
			{
				num = 134217733;
			}
			break;
		case 6u:
			if (!(obj is DateTime dateTime))
			{
				num = 134217733;
			}
			else if ((dateTime != WinConst.s_bad_date && dateTime < WinConst.s_min_date) || dateTime > WinConst.s_max_date)
			{
				num = 134217757;
			}
			break;
		case 7u:
			if (obj is short num2)
			{
				int num3 = num2;
				obj = num3;
			}
			if (!(obj is int))
			{
				num = 134217733;
			}
			break;
		case 10u:
			if (obj is int num4)
			{
				short num5 = (short)num4;
				obj = num5;
			}
			if (!(obj is short))
			{
				num = 134217733;
			}
			break;
		case 4u:
			if (!(obj is bool))
			{
				num = 134217733;
			}
			break;
		case 5u:
			if (!(obj is Guid))
			{
				num = 134217733;
			}
			break;
		case 8u:
			if (!(obj is string) && !NullableStringProperties.Contains(pid))
			{
				num = 134217733;
			}
			break;
		case 9u:
			if (!(obj is CturWork) && !(obj is ResourceEngagements.Status))
			{
				num = 134217733;
			}
			break;
		default:
			num = 134217732;
			break;
		}
		if (num != 0)
		{
			return num;
		}
		switch (type)
		{
		case 3:
		{
			if (!(this is AssnCntr))
			{
				return 134217730;
			}
			AssnCntr assnCntr = (AssnCntr)this;
			TaskCntr taskCntr2 = doc.GetTaskCntr();
			AssnNode assnNode = assnCntr.FindAssnNode(guid);
			bool flag11 = false;
			bool flag12 = false;
			bool flag13 = false;
			object obj2 = null;
			bool flag14 = false;
			RelTime val2 = WinConst.s_zero_duration;
			if (assnNode != null)
			{
				flag11 = IsNodeDirty(assnNode);
				assnNode.calCache = null;
			}
			if (m_doc.LoggingEnabled)
			{
				obj2 = GetData(guid, pid);
				DateTime? dateTime2 = obj2 as DateTime?;
				if (dateTime2.HasValue && dateTime2.Value == WinConst.s_bad_date)
				{
					obj2 = null;
				}
			}
			if (taskCntr2 != null && assnNode != null)
			{
				TaskNode taskNode3 = taskCntr2.FindTaskNode(assnNode.taskGuid);
				if (taskNode3 != null)
				{
					flag14 = taskNode3.fMilestone;
					val2 = taskNode3.durTotal;
				}
			}
			switch (pid)
			{
			case 251658273u:
			{
				string name2 = (string)obj;
				num = assnCntr.SetAssnName(guid, name2);
				break;
			}
			case 251658246u:
			{
				double wrk7 = (double)obj;
				flag12 = true;
				flag13 = true;
				num = assnCntr.SetAssnSchedWork(guid, wrk7);
				break;
			}
			case 251658247u:
			{
				double wrk13 = (double)obj;
				flag12 = true;
				flag13 = true;
				num = assnCntr.SetAssnOvtWork(guid, wrk13);
				break;
			}
			case 251658248u:
			{
				double wrk12 = (double)obj;
				flag12 = true;
				flag13 = true;
				num = assnCntr.SetAssnRemainingWork(guid, wrk12);
				break;
			}
			case 251658249u:
			{
				double wrk11 = (double)obj;
				flag12 = true;
				flag13 = true;
				num = assnCntr.SetAssnRemainingOvtWork(guid, wrk11);
				break;
			}
			case 251658250u:
			{
				double wrk10 = (double)obj;
				flag12 = true;
				flag13 = true;
				num = assnCntr.SetAssnActualWork(guid, wrk10);
				break;
			}
			case 251658251u:
			{
				double wrk9 = (double)obj;
				flag12 = true;
				flag13 = true;
				num = assnCntr.SetAssnActualOvtWork(guid, wrk9);
				break;
			}
			case 251658282u:
			{
				double wrk8 = (double)obj;
				flag12 = true;
				flag13 = true;
				num = assnCntr.SetAssnRegularWork(guid, wrk8);
				break;
			}
			case 251658252u:
			{
				DateTime dtStart = (DateTime)obj;
				flag12 = true;
				flag13 = true;
				num = assnCntr.SetAssnStartDate(guid, dtStart);
				break;
			}
			case 251658253u:
			{
				DateTime dtFinish = (DateTime)obj;
				flag12 = true;
				flag13 = true;
				num = assnCntr.SetAssnFinishDate(guid, dtFinish);
				break;
			}
			case 251658254u:
			{
				DateTime dtStop = (DateTime)obj;
				flag12 = true;
				num = assnCntr.SetAssnStopDate(guid, dtStop);
				break;
			}
			case 251658255u:
			{
				DateTime dtResume = (DateTime)obj;
				flag12 = true;
				num = assnCntr.SetAssnResumeDate(guid, dtResume);
				break;
			}
			case 251658256u:
			{
				DateTime dtActStart = (DateTime)obj;
				flag12 = true;
				flag13 = true;
				num = assnCntr.SetAssnActStartDate(guid, dtActStart);
				break;
			}
			case 251658257u:
			{
				DateTime dtActFinish = (DateTime)obj;
				flag12 = true;
				flag13 = true;
				num = assnCntr.SetAssnActFinishDate(guid, dtActFinish);
				break;
			}
			case 251658258u:
			{
				RelTime durDelay2 = (RelTime)obj;
				flag13 = true;
				flag12 = true;
				num = assnCntr.SetAssnDelay(guid, durDelay2);
				break;
			}
			case 251658259u:
			{
				double cost8 = (double)obj;
				num = assnCntr.SetAssnSchedCost(guid, cost8);
				break;
			}
			case 251658260u:
			{
				double ovtCost = (double)obj;
				num = assnCntr.SetAssnOvtCost(guid, ovtCost);
				break;
			}
			case 251658261u:
			{
				double remainingCost = (double)obj;
				num = assnCntr.SetAssnRemainingCost(guid, remainingCost);
				break;
			}
			case 251658262u:
			{
				double remainningOvtCost = (double)obj;
				num = assnCntr.SetAssnRemainingOvtCost(guid, remainningOvtCost);
				break;
			}
			case 251658263u:
			{
				double cost7 = (double)obj;
				num = assnCntr.SetAssnActualCost(guid, cost7);
				break;
			}
			case 251658264u:
			{
				double actualOvtCost = (double)obj;
				num = assnCntr.SetAssnActualOvtCost(guid, actualOvtCost);
				break;
			}
			case 251658275u:
			{
				double num16 = (double)obj;
				flag12 = true;
				flag13 = true;
				num16 *= 10000.0;
				num = assnCntr.SetAssnUnits(guid, num16);
				break;
			}
			case 251658274u:
			{
				flag12 = true;
				flag13 = true;
				double pct5 = (double)obj;
				num = assnCntr.SetAssnPctWorkComplete(guid, pct5);
				break;
			}
			case 251658281u:
				num = assnCntr.SetAssnStatus(guid, (Guid)obj);
				break;
			case 251658280u:
				num = assnCntr.SetAssnTrackingMode(guid, (int)obj);
				break;
			case 251658296u:
				num = assnCntr.SetAssnOwnerGuid(guid, (Guid)obj);
				break;
			case 251658287u:
				num = assnCntr.SetAssnSubmitNote(guid, (string)obj);
				break;
			case 251658242u:
				num = assnCntr.SetTaskGuid(guid, (Guid)obj);
				break;
			case 251658293u:
				num = assnCntr.SetRemovedByRes(guid, (bool)obj);
				break;
			case 251658286u:
				num = assnCntr.SetUpdateNeeded(guid, (bool)obj);
				break;
			case 251658295u:
				num = assnCntr.SetAssnIsConfirmed(guid, (bool)obj);
				break;
			case 251658265u:
				flag12 = true;
				flag13 = true;
				if (obj is CturWork)
				{
					CturWork remainingWorkContour = (CturWork)obj;
					if (assnNode != null)
					{
						assnNode.remainingWorkContour = remainingWorkContour;
						num = assnCntr.RecomputeAssnFromRemainingContour(assnNode);
					}
				}
				break;
			case 251658299u:
				num = assnCntr.UserSetBudgetWork(guid, (double)obj);
				break;
			case 251658300u:
				num = assnCntr.UserSetBudgetCost(guid, (double)obj);
				break;
			case 251658289u:
				num = assnCntr.SetAssnIsNew(guid, (bool)obj);
				break;
			case 251658243u:
			{
				Guid rscGuid = (Guid)obj;
				num = assnCntr.SetAssnRscGuid(guid, rscGuid);
				break;
			}
			default:
				num = 134217730;
				break;
			}
			if (assnNode != null && IsNodeDirty(assnNode) && !assnNode.fNewAssn)
			{
				TaskNode taskNode4 = taskCntr2.FindTaskNode(assnNode.taskGuid);
				if (taskNode4 != null)
				{
					taskCntr2.SetNodeDirty(taskNode4, fDirty: true);
				}
			}
			if (flag13 && assnNode != null && IsNodeDirty(assnNode))
			{
				AssnCntr.RecomputePctWorkComplete(assnNode);
				taskCntr2.RecomputeTaskWork(assnNode.taskGuid);
			}
			if (flag12 && assnNode != null && IsNodeDirty(assnNode))
			{
				taskCntr2.RecomputeTaskDur(assnNode.taskGuid, fSetAssnDirty: false);
			}
			if (assnNode != null)
			{
				TaskNode taskNode5 = taskCntr2.FindTaskNode(assnNode.taskGuid);
				if (taskNode5 != null && !taskNode5.fCostIsValid)
				{
					taskCntr2.ComputeCosts(taskNode5);
				}
			}
			if (flag14 && taskCntr2 != null && assnNode != null)
			{
				TaskNode taskNode6 = taskCntr2.FindTaskNode(assnNode.taskGuid);
				if (val2 != taskNode6.durTotal)
				{
					if (val2 == WinConst.s_zero_duration)
					{
						taskNode6.fMilestone = false;
					}
				}
				else
				{
					taskNode6.fMilestone = flag14;
				}
			}
			if (assnNode != null && doc.LoggingEnabled && num == 0)
			{
				assnNode.ChangeLog.Add(pid, obj, obj2);
			}
			if (flag11)
			{
				SetNodeDirty(assnNode, fDirty: true);
			}
			break;
		}
		case 1:
		{
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = false;
			RelTime val = WinConst.s_zero_duration;
			bool flag7 = false;
			object previousValue3 = null;
			if (!(this is TaskCntr))
			{
				return 134217730;
			}
			if (m_doc.LoggingEnabled)
			{
				previousValue3 = GetData(guid, pid);
			}
			TaskCntr taskCntr = (TaskCntr)this;
			if (taskCntr != null)
			{
				TaskNode taskNode = taskCntr.FindTaskNode(guid);
				if (taskNode != null)
				{
					flag5 = taskNode.fMilestone;
					val = TaskCntr.GetDuration(taskNode);
					flag7 = IsNodeDirty(taskNode);
				}
			}
			switch (pid)
			{
			case 184549403u:
			{
				string name = (string)obj;
				num = taskCntr.SetTaskName(guid, name);
				break;
			}
			case 184549380u:
			{
				double wrk = (double)obj;
				num = taskCntr.SetTaskSchedWork(guid, wrk);
				flag2 = true;
				flag4 = true;
				break;
			}
			case 184549381u:
			{
				double wrk2 = (double)obj;
				num = taskCntr.SetTaskOvtWork(guid, wrk2);
				flag2 = true;
				flag4 = true;
				break;
			}
			case 184549382u:
			{
				double wrk6 = (double)obj;
				num = taskCntr.SetTaskRemainingWork(guid, wrk6);
				flag2 = true;
				flag4 = true;
				break;
			}
			case 184549413u:
				num = taskCntr.SetRollupAssn(guid, (bool)obj);
				flag2 = true;
				flag4 = true;
				break;
			case 184549383u:
			{
				double wrk5 = (double)obj;
				num = TaskCntr.SetTaskRemainingOvtWork(guid, wrk5);
				flag2 = true;
				flag4 = true;
				break;
			}
			case 184549384u:
			{
				double wrk4 = (double)obj;
				num = taskCntr.SetTaskActualWork(guid, wrk4);
				flag2 = true;
				flag4 = true;
				break;
			}
			case 184549415u:
			{
				double wrk3 = (double)obj;
				num = TaskCntr.SetTaskRegularWork(guid, wrk3);
				flag2 = true;
				flag4 = true;
				break;
			}
			case 184549443u:
			{
				RelTime duration2 = (RelTime)obj;
				num = taskCntr.SetTaskSchedDuration(guid, duration2);
				flag2 = true;
				flag4 = true;
				break;
			}
			case 184549407u:
			{
				RelTime duration = (RelTime)obj;
				num = taskCntr.SetTaskRemainingDuration(guid, duration);
				flag2 = true;
				flag4 = true;
				break;
			}
			case 184549441u:
			{
				DateTime dt7 = (DateTime)obj;
				num = taskCntr.SetTaskSchedStartDate(guid, dt7);
				flag2 = true;
				break;
			}
			case 184549442u:
			{
				DateTime dt6 = (DateTime)obj;
				num = taskCntr.SetTaskSchedFinishDate(guid, dt6);
				flag2 = true;
				break;
			}
			case 184549390u:
			{
				DateTime dt5 = (DateTime)obj;
				num = taskCntr.SetTaskActualStartDate(guid, dt5, fKeepAssnActStart: false);
				flag2 = true;
				break;
			}
			case 184549391u:
			{
				DateTime dt4 = (DateTime)obj;
				num = taskCntr.SetTaskActualFinishDate(guid, dt4);
				flag2 = true;
				break;
			}
			case 184549388u:
			{
				DateTime dt3 = (DateTime)obj;
				num = taskCntr.SetTaskStopDate(guid, dt3);
				break;
			}
			case 184549389u:
			{
				DateTime dt2 = (DateTime)obj;
				num = taskCntr.SetTaskResumeDate(guid, dt2);
				break;
			}
			case 184549392u:
			{
				RelTime durDelay = (RelTime)obj;
				num = taskCntr.SetTaskDelay(guid, durDelay);
				flag2 = true;
				flag4 = true;
				break;
			}
			case 184549393u:
			{
				DateTime dt = (DateTime)obj;
				num = taskCntr.SetTaskConsDate(guid, dt);
				flag4 = true;
				break;
			}
			case 184549394u:
			{
				DateTime dtDeadline = (DateTime)obj;
				num = taskCntr.SetTaskDeadline(guid, dtDeadline);
				break;
			}
			case 184549379u:
			{
				short consType = (short)obj;
				num = taskCntr.SetTaskConsType(guid, consType);
				break;
			}
			case 184549410u:
			{
				double pct4 = (double)obj;
				num = taskCntr.SetTaskPctComplete(guid, pct4);
				break;
			}
			case 184549411u:
			{
				double pct3 = (double)obj;
				num = taskCntr.SetTaskPctWorkComplete(guid, pct3);
				break;
			}
			case 184549412u:
			{
				double pct2 = (double)obj;
				num = taskCntr.SetTaskPhyPctComplete(guid, pct2);
				break;
			}
			case 184549414u:
			{
				bool fElapsed = (bool)obj;
				num = taskCntr.SetTaskElapsed(guid, fElapsed);
				break;
			}
			case 184549419u:
			{
				Guid publishedGuid = (Guid)obj;
				num = taskCntr.SetPublishedGuid(guid, publishedGuid);
				break;
			}
			case 184549420u:
			{
				Guid parentGuid = (Guid)obj;
				num = taskCntr.SetTaskParentGuid(guid, parentGuid);
				flag6 = num == 134217734 || num == 0;
				break;
			}
			case 184549401u:
			{
				double cost3 = (double)obj;
				num = taskCntr.SetFixedCost(guid, cost3);
				break;
			}
			case 184549417u:
			{
				short taskType = Convert.ToInt16(obj, CultureInfo.InvariantCulture);
				num = taskCntr.SetTaskType(guid, taskType);
				break;
			}
			case 184549399u:
			{
				double cost2 = (double)obj;
				num = taskCntr.SetTaskActualCost(guid, cost2);
				break;
			}
			case 184549395u:
			{
				double cost = (double)obj;
				num = taskCntr.SetTaskSchedCost(guid, cost);
				break;
			}
			case 184549421u:
			{
				bool fIsMarked = (bool)obj;
				num = taskCntr.SetTaskIsMarked(guid, fIsMarked);
				break;
			}
			case 184549378u:
			{
				Guid calGuid = (Guid)obj;
				num = taskCntr.SetTaskCalGuid(guid, calGuid);
				flag2 = true;
				flag4 = true;
				break;
			}
			case 184549439u:
				num = taskCntr.SetTaskIsActive(guid, (bool)obj);
				flag2 = true;
				flag4 = true;
				break;
			case 184549402u:
			{
				short fixedCostAccrual = (short)obj;
				num = taskCntr.SetTaskFixedCostAccrual(guid, fixedCostAccrual);
				break;
			}
			case 184549440u:
				num = taskCntr.SetTaskIsFreeForm(guid, (bool)obj);
				flag2 = true;
				flag4 = true;
				break;
			case 184549386u:
				num = taskCntr.SetTaskStartDate(guid, (DateTime)obj);
				flag2 = true;
				flag4 = true;
				break;
			case 184549387u:
				num = taskCntr.SetTaskFinishDate(guid, (DateTime)obj);
				flag2 = true;
				flag4 = true;
				break;
			case 184549405u:
				num = taskCntr.SetTaskTotalDuration(guid, (RelTime)obj);
				flag2 = true;
				flag4 = true;
				break;
			case 184549444u:
				num = taskCntr.SetTaskFreeFormStartString(guid, (string)obj);
				flag2 = true;
				flag4 = true;
				break;
			case 184549445u:
				num = taskCntr.SetTaskFreeFormFinishString(guid, (string)obj);
				flag2 = true;
				flag4 = true;
				break;
			case 184549446u:
				num = taskCntr.SetTaskFreeFormDurationString(guid, (string)obj);
				flag2 = true;
				flag4 = true;
				break;
			case 184549450u:
			{
				short durationFormat2 = Convert.ToInt16(obj, CultureInfo.InvariantCulture);
				num = taskCntr.SetTaskSchedDurationFormat(guid, durationFormat2);
				break;
			}
			case 184549408u:
			{
				short durationFormat = Convert.ToInt16(obj, CultureInfo.InvariantCulture);
				num = taskCntr.SetTaskDurationFormat(guid, durationFormat);
				break;
			}
			case 184549451u:
				num = taskCntr.SetTaskStatusManager(guid, (Guid)obj);
				break;
			case 184549430u:
				return taskCntr.SetTaskMilestone(guid, (bool)obj);
			case 184549437u:
			{
				short taskPriority = (short)obj;
				num = taskCntr.SetTaskPriority(guid, taskPriority);
				break;
			}
			default:
				num = 134217730;
				break;
			}
			TaskNode taskNode2 = taskCntr.GetTaskNode(guid);
			if (taskNode2 != null && IsNodeDirty(taskNode2))
			{
				taskCntr.RecomputeTaskWork(taskNode2.guid);
				taskCntr.RecomputeTaskDur(taskNode2.guid, fSetAssnDirty: true);
				if (flag3 || flag2)
				{
					taskCntr.ComputePctComplete(taskNode2);
				}
				taskCntr.ComputePctWorkComplete(taskNode2);
				if (flag4 && TaskCntr.IsInProgressTask(taskNode2))
				{
					TaskCntr.InvalidateADur(taskNode2, fValid: true);
				}
			}
			if (taskNode2 != null && doc.LoggingEnabled && (num == 0 || flag6))
			{
				taskNode2.ChangeLog.Add(pid, obj, previousValue3);
			}
			if (flag5)
			{
				if (val != taskNode2.durTotal)
				{
					if (val == WinConst.s_zero_duration)
					{
						taskNode2.fMilestone = false;
					}
				}
				else
				{
					taskNode2.fMilestone = flag5;
				}
			}
			if (flag7)
			{
				SetNodeDirty(taskNode2, fDirty: true);
			}
			break;
		}
		case 2:
		{
			if (!(this is RscCntr))
			{
				return 134217730;
			}
			RscCntr rscCntr = (RscCntr)this;
			doc.GetTaskCntr();
			doc.GetAssnCntr();
			bool flag8 = false;
			bool flag9 = false;
			RscNode rscNode = rscCntr.FindRscNode(guid);
			object previousValue4 = null;
			if (rscCntr != null && rscNode != null)
			{
				flag9 = IsNodeDirty(rscNode);
			}
			if (m_doc.LoggingEnabled)
			{
				previousValue4 = GetData(guid, pid);
			}
			switch (pid)
			{
			case 201326619u:
			{
				double cost6 = (double)obj;
				flag8 = true;
				num = rscCntr.SetRscStdRate(guid, cost6);
				break;
			}
			case 201326620u:
			{
				double cost5 = (double)obj;
				flag8 = true;
				num = rscCntr.SetRscOvtRate(guid, cost5);
				break;
			}
			case 201326621u:
			{
				double cost4 = (double)obj;
				flag8 = true;
				num = rscCntr.SetRscCostPerUse(guid, cost4);
				break;
			}
			case 201326594u:
			{
				Guid calGuid2 = (Guid)obj;
				num = RscCntr.SetRscCalGuid(guid, calGuid2);
				break;
			}
			default:
				num = 134217730;
				break;
			}
			if (rscNode != null)
			{
				if (flag8)
				{
					rscCntr.ComputeCosts(rscNode);
				}
				if (doc.LoggingEnabled && num == 0)
				{
					rscNode.ChangeLog.Add(pid, obj, previousValue4);
				}
			}
			if (flag9)
			{
				SetNodeDirty(rscNode, fDirty: true);
			}
			break;
		}
		case 6:
		{
			if (!(this is LinkCntr linkCntr))
			{
				return 134217730;
			}
			bool flag10 = false;
			LinkNode linkNode = linkCntr.FindLinkNode(guid);
			object previousValue5 = null;
			if (linkNode != null)
			{
				flag10 = IsNodeDirty(linkNode);
			}
			if (m_doc.LoggingEnabled)
			{
				previousValue5 = GetData(guid, pid);
			}
			num = pid switch
			{
				234881028u => linkCntr.SetLinkType(guid, (short)obj), 
				234881029u => linkCntr.SetLinkLag(guid, (int)obj), 
				234881030u => linkCntr.SetLinkLagFormat(guid, (short)obj), 
				234881026u => linkCntr.SetLinkPredecessorTaskGuid(guid, (Guid)obj), 
				234881027u => linkCntr.SetLinkSuccessorTaskGuid(guid, (Guid)obj), 
				_ => 134217730, 
			};
			if (linkNode != null && doc.LoggingEnabled && num == 0)
			{
				linkNode.ChangeLog.Add(pid, obj, previousValue5);
			}
			if (flag10)
			{
				SetNodeDirty(linkNode, fDirty: true);
			}
			break;
		}
		case 8:
		{
			bool fDirty = false;
			EngagementNode node = null;
			num = EngagementContainer.GetEngagementNodeFromContainer(this, guid, out node, out fDirty);
			if (num != 0)
			{
				break;
			}
			EngagementContainer engagementContainer = this as EngagementContainer;
			object previousValue2 = null;
			if (m_doc.LoggingEnabled)
			{
				previousValue2 = GetData(guid, pid);
			}
			switch (pid)
			{
			case 436207617u:
				num = engagementContainer.SetEngagementGuid(guid, (Guid)obj);
				break;
			case 436207618u:
				num = engagementContainer.SetEngagementName(guid, (string)obj);
				break;
			case 436207619u:
				num = engagementContainer.SetEngagementProjectGuid(guid, (Guid)obj);
				break;
			case 436207620u:
				num = engagementContainer.SetEngagementProjectName(guid, (string)obj);
				break;
			case 436207621u:
				num = engagementContainer.SetEngagementResourceGuid(guid, (Guid)obj, EngagementDataType.Committed);
				break;
			case 436207622u:
				num = engagementContainer.SetEngagementResourceName(guid, (string)obj);
				break;
			case 436207623u:
				num = engagementContainer.SetEngagementLastModifiedByResourceGuid(guid, (Guid)obj);
				break;
			case 436207624u:
				num = engagementContainer.SetEngagementLastModifiedByResourceName(guid, (string)obj);
				break;
			case 436207625u:
				num = engagementContainer.SetEngagementSubmitterResourceGuid(guid, (Guid)obj);
				break;
			case 436207626u:
				num = engagementContainer.SetEngagementSubmitterResourceName(guid, (string)obj);
				break;
			case 436207627u:
				num = engagementContainer.SetEngagementReviewerResourceGuid(guid, (Guid)obj);
				break;
			case 436207628u:
				num = engagementContainer.SetEngagementReviewerResourceName(guid, (string)obj);
				break;
			case 436207629u:
				num = engagementContainer.SetEngagementCreatedDate(guid, (DateTime)obj);
				break;
			case 436207630u:
				num = engagementContainer.SetEngagementSubmittedDate(guid, (DateTime)obj);
				break;
			case 436207631u:
				num = engagementContainer.SetEngagementReviewedDate(guid, (DateTime)obj);
				break;
			case 436207632u:
				num = engagementContainer.SetEngagementLastModifiedDate(guid, (DateTime)obj);
				break;
			case 436207633u:
				num = engagementContainer.SetEngagementStartDate(guid, EngagementDataType.Draft, (DateTime)obj);
				break;
			case 436207634u:
				num = engagementContainer.SetEngagementFinishDate(guid, EngagementDataType.Draft, (DateTime)obj);
				break;
			case 436207635u:
			{
				double num15 = (double)obj;
				num15 *= 10000.0;
				num = engagementContainer.SetEngagementMaxUnits(guid, EngagementDataType.Draft, num15);
				break;
			}
			case 436207636u:
				num = engagementContainer.SetEngagementWork(guid, EngagementDataType.Draft, (double)obj);
				break;
			case 436207637u:
				num = engagementContainer.SetEngagementStartDate(guid, EngagementDataType.Proposed, (DateTime)obj);
				break;
			case 436207638u:
				num = engagementContainer.SetEngagementFinishDate(guid, EngagementDataType.Proposed, (DateTime)obj);
				break;
			case 436207639u:
			{
				double num14 = (double)obj;
				num14 *= 10000.0;
				num = engagementContainer.SetEngagementMaxUnits(guid, EngagementDataType.Proposed, num14);
				break;
			}
			case 436207640u:
				num = engagementContainer.SetEngagementWork(guid, EngagementDataType.Proposed, (double)obj);
				break;
			case 436207641u:
				num = engagementContainer.SetEngagementStatus(guid, ResourceEngagements.Status.Committed, alwaysCopyContour: false);
				if (num == 0)
				{
					num = engagementContainer.SetEngagementStartDate(guid, EngagementDataType.Committed, (DateTime)obj);
				}
				break;
			case 436207642u:
				num = engagementContainer.SetEngagementStatus(guid, ResourceEngagements.Status.Committed, alwaysCopyContour: false);
				if (num == 0)
				{
					num = engagementContainer.SetEngagementFinishDate(guid, EngagementDataType.Committed, (DateTime)obj);
				}
				break;
			case 436207643u:
			{
				double num13 = (double)obj;
				num13 *= 10000.0;
				num = engagementContainer.SetEngagementStatus(guid, ResourceEngagements.Status.Committed, alwaysCopyContour: false);
				if (num == 0)
				{
					num = engagementContainer.SetEngagementMaxUnits(guid, EngagementDataType.Committed, num13);
				}
				break;
			}
			case 436207644u:
				num = engagementContainer.SetEngagementStatus(guid, ResourceEngagements.Status.Committed, alwaysCopyContour: false);
				if (num == 0)
				{
					num = engagementContainer.SetEngagementWork(guid, EngagementDataType.Committed, (double)obj);
				}
				break;
			case 436207645u:
				num = engagementContainer.SetEngagementStatus(guid, (ResourceEngagements.Status)obj);
				break;
			case 436207646u:
				num = engagementContainer.SetEngagementRevisionCounter(guid, EngagementDataType.Draft, (int)obj);
				break;
			case 436207647u:
				num = engagementContainer.SetEngagementRevisionCounter(guid, EngagementDataType.Proposed, (int)obj);
				break;
			case 436207648u:
				num = engagementContainer.SetEngagementRevisionCounter(guid, EngagementDataType.Committed, (int)obj);
				break;
			case 436207649u:
				num = engagementContainer.SetEngagementWorkTable(guid, EngagementDataType.Draft, (CturWork)obj);
				break;
			case 436207650u:
				num = engagementContainer.SetEngagementWorkTable(guid, EngagementDataType.Proposed, (CturWork)obj);
				break;
			case 436207651u:
				num = engagementContainer.SetEngagementStatus(guid, ResourceEngagements.Status.Committed, alwaysCopyContour: false);
				if (num == 0)
				{
					num = engagementContainer.SetEngagementWorkTable(guid, EngagementDataType.Committed, (CturWork)obj);
				}
				break;
			default:
				ULS.SendTraceTag(6867078u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Unsupported pid for Engagement Edit");
				num = 134217730;
				break;
			}
			if (doc.LoggingEnabled && num == 0)
			{
				node.ChangeLog.Add(pid, obj, previousValue2);
			}
			if (!fDirty)
			{
				SetNodeDirty(node, fDirty: true);
			}
			break;
		}
		case 7:
		{
			if (!(this is DocCntr docCntr))
			{
				return 134217730;
			}
			bool flag = false;
			DocNode docNode = (DocNode)docCntr.FindProjNode(guid);
			object previousValue = null;
			if (docNode != null)
			{
				flag = IsNodeDirty(docNode);
			}
			if (m_doc.LoggingEnabled)
			{
				previousValue = GetData(guid, pid);
			}
			num = 134217730;
			if (docNode != null && doc.LoggingEnabled && num == 0)
			{
				docNode.ChangeLog.Add(pid, obj, previousValue);
			}
			if (flag)
			{
				SetNodeDirty(docNode, fDirty: true);
			}
			break;
		}
		default:
			num = 134217730;
			break;
		}
		return num;
	}

	public int SetCustomFieldName(Guid propertyID, string name)
	{
		m_customFieldNames[propertyID] = name;
		return 0;
	}

	public int GetCustomFieldName(Guid propertyID, out string name)
	{
		name = null;
		if (m_customFieldNames.ContainsKey(propertyID))
		{
			name = m_customFieldNames[propertyID];
			return 0;
		}
		return 134217744;
	}

	public int SetCustomFieldType(Guid propertyID, CustomField.LocalType cfType)
	{
		m_customFieldTypes[propertyID] = cfType;
		return 0;
	}

	public int GetCustomFieldType(Guid propertyID, out CustomField.LocalType cfType)
	{
		cfType = CustomField.LocalType.Text;
		if (m_customFieldTypes.ContainsKey(propertyID))
		{
			cfType = m_customFieldTypes[propertyID];
			return 0;
		}
		return 134217744;
	}

	public int SetCustomFieldData(Guid guid, Guid propertyID, object obj, bool isMultiValued)
	{
		ProjNode projNode = FindProjNode(guid);
		if (projNode == null)
		{
			return 134217734;
		}
		object customFieldData = GetCustomFieldData(guid, propertyID);
		if (isMultiValued)
		{
			if (!(obj is LookupTableValueData item))
			{
				return 134217739;
			}
			List<LookupTableValueData> list = ((customFieldData == null) ? new List<LookupTableValueData>() : ((List<LookupTableValueData>)customFieldData));
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].LTGuid.Equals(item.LTGuid))
				{
					return 0;
				}
			}
			list.Add(item);
			if (doc.LoggingEnabled)
			{
				string cfName = null;
				CustomField.LocalType cfType = CustomField.LocalType.Text;
				if (m_customFieldNames.ContainsKey(propertyID))
				{
					cfName = m_customFieldNames[propertyID];
				}
				if (m_customFieldTypes.ContainsKey(propertyID))
				{
					cfType = m_customFieldTypes[propertyID];
				}
				projNode.ChangeLog.Add(uint.MaxValue, new CustomFieldChangeData(propertyID, obj, cfName, cfType), new CustomFieldChangeData(propertyID, customFieldData, cfName, cfType));
			}
			projNode.CustomFieldDirty[propertyID] = true;
			projNode.CustomFieldValues[propertyID] = list;
			SetNodeDirty(projNode, fDirty: true);
			return 0;
		}
		if (obj == null || obj == DBNull.Value)
		{
			projNode.CustomFieldValues[propertyID] = null;
			SetNodeDirty(projNode, fDirty: true);
			if (doc.LoggingEnabled)
			{
				string cfName2 = null;
				CustomField.LocalType cfType2 = CustomField.LocalType.Text;
				if (m_customFieldNames.ContainsKey(propertyID))
				{
					cfName2 = m_customFieldNames[propertyID];
				}
				if (m_customFieldTypes.ContainsKey(propertyID))
				{
					cfType2 = m_customFieldTypes[propertyID];
				}
				projNode.ChangeLog.Add(uint.MaxValue, new CustomFieldChangeData(propertyID, null, cfName2, cfType2), new CustomFieldChangeData(propertyID, customFieldData, cfName2, cfType2));
			}
		}
		else if (!projNode.CustomFieldValues.ContainsKey(propertyID) || !ObjectsEqual(projNode.CustomFieldValues[propertyID], obj))
		{
			int num = ValidateCustomFieldValue(obj);
			if (num != 0)
			{
				return num;
			}
			projNode.CustomFieldDirty[propertyID] = true;
			projNode.CustomFieldValues[propertyID] = obj;
			SetNodeDirty(projNode, fDirty: true);
			if (doc.LoggingEnabled)
			{
				string cfName3 = null;
				CustomField.LocalType cfType3 = CustomField.LocalType.Text;
				if (m_customFieldNames.ContainsKey(propertyID))
				{
					cfName3 = m_customFieldNames[propertyID];
				}
				if (m_customFieldTypes.ContainsKey(propertyID))
				{
					cfType3 = m_customFieldTypes[propertyID];
				}
				projNode.ChangeLog.Add(uint.MaxValue, new CustomFieldChangeData(propertyID, obj, cfName3, cfType3), new CustomFieldChangeData(propertyID, customFieldData, cfName3, cfType3));
			}
		}
		return 0;
	}

	private static bool ObjectsEqual(object o1, object o2)
	{
		if (o1 == null == (o2 == null))
		{
			return o1?.Equals(o2) ?? true;
		}
		return false;
	}

	private static int ValidateCustomFieldValue(object obj)
	{
		if (obj is string && obj.ToString().Length > 255)
		{
			return 134217739;
		}
		return 0;
	}

	public object GetData(Guid guid, uint pid)
	{
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		int type = GetType(pid);
		int num = 0;
		int type2 = GetType(m_cntrType);
		ProjProperty projProperty = null;
		object result = null;
		if (type != type2)
		{
			num = 134217731;
			return result;
		}
		if (!HasGuid(guid) && LoadGuid(guid) != 0)
		{
			num = 134217729;
			return result;
		}
		projProperty = GetPropInfoPid(pid);
		if (projProperty == null)
		{
			num = 134217730;
			return result;
		}
		switch (type)
		{
		case 3:
		{
			if (!(this is AssnCntr))
			{
				num = 134217730;
				return num;
			}
			AssnCntr assnCntr = (AssnCntr)this;
			switch (pid)
			{
			case 251658273u:
				result = assnCntr.GetAssnName(guid);
				break;
			case 251658246u:
				result = assnCntr.GetAssnSchedWork(guid);
				break;
			case 251658247u:
				result = assnCntr.GetAssnOvtWork(guid);
				break;
			case 251658248u:
				result = assnCntr.GetAssnRemainingWork(guid);
				break;
			case 251658249u:
				result = assnCntr.GetAssnRemainingOvtWork(guid);
				break;
			case 251658250u:
				result = assnCntr.GetAssnActualWork(guid);
				break;
			case 251658251u:
				result = assnCntr.GetAssnActualOvtWork(guid);
				break;
			case 251658252u:
				result = assnCntr.GetAssnStartDate(guid);
				break;
			case 251658253u:
				result = assnCntr.GetAssnFinishDate(guid);
				break;
			case 251658254u:
				result = assnCntr.GetAssnStopDate(guid);
				break;
			case 251658255u:
				result = assnCntr.GetAssnResumeDate(guid);
				break;
			case 251658256u:
				result = assnCntr.GetAssnActStartDate(guid);
				break;
			case 251658257u:
				result = assnCntr.GetAssnActFinishDate(guid);
				break;
			case 251658258u:
				result = assnCntr.GetAssnDelay(guid);
				break;
			case 251658259u:
				result = assnCntr.GetAssnSchedCost(guid);
				break;
			case 251658260u:
				result = assnCntr.GetAssnOvtCost(guid);
				break;
			case 251658261u:
				result = assnCntr.GetAssnRemainingCost(guid);
				break;
			case 251658262u:
				result = assnCntr.GetAssnRemainingOvtCost(guid);
				break;
			case 251658263u:
				result = assnCntr.GetAssnActualCost(guid);
				break;
			case 251658264u:
				result = assnCntr.GetAssnActualOvtCost(guid);
				break;
			case 251658274u:
				result = assnCntr.GetAssnPctWrkComplete(guid);
				break;
			case 251658242u:
				result = assnCntr.GetTaskGuid(guid);
				break;
			}
			break;
		}
		case 1:
		{
			if (!(this is TaskCntr))
			{
				num = 134217730;
				return num;
			}
			TaskCntr taskCntr = (TaskCntr)this;
			TaskNode taskNode = taskCntr.FindTaskNode(guid);
			if (taskNode == null)
			{
				return null;
			}
			switch (pid)
			{
			case 184549440u:
				result = taskNode.fFreeform;
				break;
			case 184549443u:
				result = RelTime.op_Implicit(taskNode.durTotal);
				break;
			case 184549450u:
				result = taskNode.durFormat;
				break;
			case 184549407u:
				result = RelTime.op_Implicit(taskNode.durRemaining);
				break;
			case 184549441u:
				result = taskNode.dtStart;
				break;
			case 184549393u:
				result = taskNode.dtConstraint;
				break;
			case 184549442u:
				result = taskNode.dtFinish;
				break;
			case 184549390u:
				result = taskNode.dtActualStart;
				break;
			case 184549391u:
				result = taskNode.dtActualFinish;
				break;
			case 184549406u:
				result = RelTime.op_Implicit(taskNode.durActual);
				break;
			case 184549388u:
				result = taskNode.dtStop;
				break;
			case 184549389u:
				result = taskNode.dtResume;
				break;
			case 184549405u:
				result = RelTime.op_Implicit(taskNode.durFreeform);
				break;
			case 184549408u:
				result = taskNode.durFreeformFormat;
				break;
			case 184549446u:
				result = taskNode.freeformDurationString;
				break;
			case 184549387u:
				result = taskNode.dtFreeformFinish;
				break;
			case 184549445u:
				result = taskNode.freeformFinishString;
				break;
			case 184549386u:
				result = taskNode.dtFreeformStart;
				break;
			case 184549444u:
				result = taskNode.freeformStartString;
				break;
			}
			break;
		}
		case 8:
		{
			if (!(this is EngagementContainer))
			{
				num = 134217730;
				return num;
			}
			EngagementContainer engagementContainer = (EngagementContainer)this;
			EngagementNode engagementNode = engagementContainer.FindEngagementNode(guid);
			EngagementVersion version = engagementNode.GetVersion(EngagementDataType.Draft);
			EngagementVersion version2 = engagementNode.GetVersion(EngagementDataType.Proposed);
			EngagementVersion version3 = engagementNode.GetVersion(EngagementDataType.Committed);
			if (engagementNode == null)
			{
				num = 134217734;
				return num;
			}
			switch (pid)
			{
			case 436207617u:
				result = engagementNode.guid;
				break;
			case 436207618u:
				result = engagementNode.engagementName;
				break;
			case 436207619u:
				result = engagementNode.projectGuid;
				break;
			case 436207620u:
				result = engagementNode.projectName;
				break;
			case 436207621u:
				result = engagementNode.resourceGuid;
				break;
			case 436207622u:
				result = engagementNode.resourceName;
				break;
			case 436207623u:
				result = engagementNode.lastModifiedByResourceGuid;
				break;
			case 436207624u:
				result = engagementNode.lastModifiedByResourceName;
				break;
			case 436207625u:
				result = engagementNode.submitterResourceGuid;
				break;
			case 436207626u:
				result = engagementNode.submitterResourceName;
				break;
			case 436207627u:
				result = engagementNode.reviewerResourceGuid;
				break;
			case 436207628u:
				result = engagementNode.reviewerResourceName;
				break;
			case 436207629u:
				result = engagementNode.createdDate;
				break;
			case 436207630u:
				result = engagementNode.submittedDate;
				break;
			case 436207631u:
				result = engagementNode.reviewedDate;
				break;
			case 436207632u:
				result = engagementNode.lastModifiedDate;
				break;
			case 436207633u:
				result = version.StartDate;
				break;
			case 436207634u:
				result = version.FinishDate;
				break;
			case 436207635u:
				result = version.MaxUnits / 10000.0;
				break;
			case 436207636u:
				result = version.Work;
				break;
			case 436207637u:
				result = version2.StartDate;
				break;
			case 436207638u:
				result = version2.FinishDate;
				break;
			case 436207639u:
				result = version2.MaxUnits / 10000.0;
				break;
			case 436207640u:
				result = version2.Work;
				break;
			case 436207641u:
				result = version3.StartDate;
				break;
			case 436207642u:
				result = version3.FinishDate;
				break;
			case 436207643u:
				result = version3.MaxUnits / 10000.0;
				break;
			case 436207644u:
				result = version3.Work;
				break;
			case 436207645u:
				result = engagementNode.Status;
				break;
			case 436207646u:
				result = version.RevisionCounter;
				break;
			case 436207647u:
				result = version2.RevisionCounter;
				break;
			case 436207648u:
				result = version3.RevisionCounter;
				break;
			case 436207649u:
				result = version.Contour;
				break;
			case 436207650u:
				result = version2.Contour;
				break;
			case 436207651u:
				result = version3.Contour;
				break;
			case 436207652u:
				result = version.CustomContour;
				break;
			case 436207653u:
				result = version2.CustomContour;
				break;
			case 436207654u:
				result = version3.CustomContour;
				break;
			default:
				ULS.SendTraceTag(6867079u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Unsupported pid for Engagement Read");
				break;
			}
			break;
		}
		default:
			num = 134217730;
			break;
		}
		return result;
	}

	public object GetCustomFieldData(Guid guid, Guid propertyID)
	{
		object result = null;
		ProjNode projNode = FindProjNode(guid);
		if (projNode != null && projNode.CustomFieldValues.ContainsKey(propertyID))
		{
			result = projNode.CustomFieldValues[propertyID];
		}
		return result;
	}

	public int SetPeriodData(Guid guid, uint pid, DateTime dtStart, DateTime dtEnd, object obj, bool fRollup, bool fDisableSlowTaskRecompution)
	{
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		int type = GetType(pid);
		int num = 0;
		int type2 = GetType(m_cntrType);
		ProjProperty projProperty = null;
		if (type != type2)
		{
			return 134217731;
		}
		if (!HasGuid(guid))
		{
			num = LoadGuid(guid);
			if (num != 0)
			{
				return 134217729;
			}
		}
		projProperty = GetPropInfoPid(pid);
		if (projProperty == null)
		{
			return 134217730;
		}
		if (dtEnd < dtStart)
		{
			return 134217736;
		}
		switch (projProperty.type)
		{
		case 1u:
		case 2u:
		case 11u:
			if (!(obj is double))
			{
				num = 134217733;
			}
			break;
		case 3u:
			if (!(obj is int))
			{
				num = 134217733;
			}
			break;
		case 6u:
			if (!(obj is DateTime))
			{
				num = 134217733;
			}
			break;
		case 7u:
			if (!(obj is int))
			{
				num = 134217733;
			}
			break;
		case 10u:
			if (!(obj is short))
			{
				num = 134217733;
			}
			break;
		default:
			num = 134217732;
			break;
		}
		if (num != 0)
		{
			return num;
		}
		switch (type)
		{
		case 3:
		{
			if (!(this is AssnCntr))
			{
				return 134217730;
			}
			AssnCntr assnCntr = (AssnCntr)this;
			TaskCntr taskCntr = doc.GetTaskCntr();
			AssnNode assnNode = assnCntr.FindAssnNode(guid);
			bool flag = false;
			if (assnNode != null)
			{
				flag = IsNodeDirty(assnNode);
			}
			switch (pid)
			{
			case 251658246u:
			{
				double wrk6 = (double)obj;
				num = assnCntr.SetPeriodAssnSchedWork(guid, dtStart, dtEnd, wrk6, fRollup);
				break;
			}
			case 251658247u:
			{
				double wrk5 = (double)obj;
				num = assnCntr.SetPeriodAssnOvtWork(guid, dtStart, dtEnd, wrk5, fRollup);
				break;
			}
			case 251658248u:
			{
				double wrk4 = (double)obj;
				num = assnCntr.SetPeriodAssnRemainingWork(guid, dtStart, dtEnd, wrk4, fRollup);
				break;
			}
			case 251658249u:
			{
				double wrk3 = (double)obj;
				num = assnCntr.SetPeriodAssnRemainingOvtWork(guid, dtStart, dtEnd, wrk3, fRollup);
				break;
			}
			case 251658250u:
			{
				double wrk2 = (double)obj;
				num = assnCntr.SetPeriodAssnActualWork(guid, dtStart, dtEnd, wrk2, fRollup);
				break;
			}
			case 251658251u:
			{
				double wrk = (double)obj;
				num = assnCntr.SetPeriodAssnActualOvtWork(guid, dtStart, dtEnd, wrk, fRollup);
				break;
			}
			case 251658252u:
			{
				DateTime dt2 = (DateTime)obj;
				num = assnCntr.SetPeriodAssnStartDate(guid, dtStart, dtEnd, dt2, fRollup);
				break;
			}
			case 251658253u:
			{
				DateTime dt = (DateTime)obj;
				num = assnCntr.SetPeriodAssnFinishDate(guid, dtStart, dtEnd, dt, fRollup);
				break;
			}
			case 251658254u:
			{
				DateTime dtStop = (DateTime)obj;
				num = assnCntr.SetPeriodAssnStopDate(guid, dtStart, dtEnd, dtStop, fRollup);
				break;
			}
			case 251658255u:
			{
				DateTime dtResume = (DateTime)obj;
				num = assnCntr.SetPeriodAssnResumeDate(guid, dtStart, dtEnd, dtResume, fRollup);
				break;
			}
			case 251658256u:
			{
				DateTime dtActStart = (DateTime)obj;
				num = assnCntr.SetPeriodAssnActStartDate(guid, dtStart, dtEnd, dtActStart, fRollup);
				break;
			}
			case 251658257u:
			{
				DateTime dtActFinish = (DateTime)obj;
				num = assnCntr.SetPeriodAssnActFinishDate(guid, dtStart, dtEnd, dtActFinish, fRollup);
				break;
			}
			case 251658258u:
			{
				RelTime durDelay = (RelTime)obj;
				num = assnCntr.SetPeriodAssnDelay(guid, dtStart, dtEnd, durDelay, fRollup);
				break;
			}
			case 251658259u:
			{
				double schedCost = (double)obj;
				num = assnCntr.SetPeriodAssnSchedCost(guid, dtStart, dtEnd, schedCost, fRollup);
				break;
			}
			case 251658260u:
			{
				double ovtCost = (double)obj;
				num = assnCntr.SetPeriodAssnOvtCost(guid, dtStart, dtEnd, ovtCost, fRollup);
				break;
			}
			case 251658261u:
			{
				double remainingCost = (double)obj;
				num = assnCntr.SetPeriodAssnRemainingCost(guid, dtStart, dtEnd, remainingCost, fRollup);
				break;
			}
			case 251658262u:
			{
				double remainningOvtCost = (double)obj;
				num = assnCntr.SetPeriodAssnRemainingOvtCost(guid, dtStart, dtEnd, remainningOvtCost, fRollup);
				break;
			}
			case 251658263u:
			{
				double cost = (double)obj;
				num = assnCntr.SetPeriodAssnActualCost(guid, dtStart, dtEnd, cost, fRollup);
				break;
			}
			case 251658264u:
			{
				double actualOvtCost = (double)obj;
				num = assnCntr.SetPeriodAssnActualOvtCost(guid, dtStart, dtEnd, actualOvtCost, fRollup);
				break;
			}
			}
			bool fRecomputeDur = false;
			bool fRecomputeWork = false;
			doc.DoesChangeAffectTask(pid, out fRecomputeWork, out fRecomputeDur);
			assnNode = assnCntr.FindAssnNode(guid);
			if (fRecomputeWork && assnNode != null && IsNodeDirty(assnNode))
			{
				AssnCntr.RecomputePctWorkComplete(assnNode);
				if (!fDisableSlowTaskRecompution)
				{
					taskCntr.RecomputeTaskWork(assnNode.taskGuid);
				}
			}
			if (fRecomputeDur && !fDisableSlowTaskRecompution && assnNode != null && IsNodeDirty(assnNode))
			{
				taskCntr.RecomputeTaskDur(assnNode.taskGuid, fSetAssnDirty: false);
			}
			if (assnNode != null && doc.LoggingEnabled && num == 0)
			{
				assnNode.ChangeLog.Add(pid, dtStart, dtEnd, obj);
			}
			if (assnNode != null && flag)
			{
				SetNodeDirty(assnNode, fDirty: true);
			}
			break;
		}
		case 8:
		{
			bool fDirty = false;
			EngagementNode node = null;
			num = EngagementContainer.GetEngagementNodeFromContainer(this, guid, out node, out fDirty);
			if (num != 0)
			{
				break;
			}
			EngagementContainer engagementContainer = this as EngagementContainer;
			try
			{
				double num2 = (double)obj;
				if (num2 < 0.0)
				{
					num = 134217750;
				}
				else
				{
					switch (pid)
					{
					case 436207636u:
						num = engagementContainer.SetPeriodEngagementWork(guid, EngagementDataType.Draft, dtStart, dtEnd, num2);
						break;
					case 436207640u:
						num = engagementContainer.SetPeriodEngagementWork(guid, EngagementDataType.Proposed, dtStart, dtEnd, num2);
						break;
					case 436207644u:
						if (num == 0)
						{
							num = engagementContainer.SetPeriodEngagementWork(guid, EngagementDataType.Committed, dtStart, dtEnd, num2);
						}
						break;
					case 436207635u:
						num = engagementContainer.SetPeriodEngagementUnits(guid, EngagementDataType.Draft, dtStart, dtEnd, num2);
						break;
					case 436207639u:
						num = engagementContainer.SetPeriodEngagementUnits(guid, EngagementDataType.Proposed, dtStart, dtEnd, num2);
						break;
					case 436207643u:
						if (num == 0)
						{
							num = engagementContainer.SetPeriodEngagementUnits(guid, EngagementDataType.Committed, dtStart, dtEnd, num2);
						}
						break;
					default:
						ULS.SendTraceTag(6867080u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Unsupported pid for Time Phased Engagement Edit");
						break;
					}
				}
			}
			catch (InvalidCastException)
			{
				num = 134217750;
			}
			if (doc.LoggingEnabled && num == 0)
			{
				node.ChangeLog.Add(pid, dtStart, dtEnd, obj);
			}
			if (!fDirty)
			{
				SetNodeDirty(node, fDirty: true);
			}
			break;
		}
		default:
			num = 134217730;
			break;
		}
		return num;
	}

	public object GetPeriodData(Guid guid, uint pid, DateTime dtStart, DateTime dtEnd)
	{
		int type = GetType(pid);
		int num = 0;
		int type2 = GetType(m_cntrType);
		ProjProperty projProperty = null;
		object result = null;
		if (type != type2)
		{
			num = 134217731;
			return result;
		}
		if (!HasGuid(guid) && LoadGuid(guid) != 0)
		{
			num = 134217729;
			return result;
		}
		projProperty = GetPropInfoPid(pid);
		if (projProperty == null)
		{
			num = 134217730;
			return result;
		}
		if (dtEnd < dtStart)
		{
			num = 134217736;
			return result;
		}
		switch (type)
		{
		case 3:
		{
			if (!(this is AssnCntr))
			{
				num = 134217730;
				return num;
			}
			AssnCntr assnCntr = (AssnCntr)this;
			doc.GetTaskCntr();
			switch (pid)
			{
			case 251658246u:
				result = assnCntr.GetPeriodAssnSchedWork(guid, dtStart, dtEnd);
				break;
			case 251658247u:
				result = assnCntr.GetPeriodAssnOvtWork(guid, dtStart, dtEnd);
				break;
			case 251658248u:
				result = assnCntr.GetPeriodAssnRemainingWork(guid, dtStart, dtEnd);
				break;
			case 251658249u:
				result = assnCntr.GetPeriodAssnRemainingOvtWork(guid, dtStart, dtEnd);
				break;
			case 251658250u:
				result = assnCntr.GetPeriodAssnActualWork(guid, dtStart, dtEnd);
				break;
			case 251658251u:
				result = assnCntr.GetPeriodAssnActualOvtWork(guid, dtStart, dtEnd);
				break;
			case 251658252u:
				result = assnCntr.GetPeriodAssnStartDate(guid, dtStart, dtEnd);
				break;
			case 251658253u:
				result = assnCntr.GetPeriodAssnFinishDate(guid, dtStart, dtEnd);
				break;
			case 251658254u:
				result = assnCntr.GetPeriodAssnStopDate(guid, dtStart, dtEnd);
				break;
			case 251658255u:
				result = assnCntr.GetPeriodAssnResumeDate(guid, dtStart, dtEnd);
				break;
			case 251658256u:
				result = assnCntr.GetPeriodAssnActStartDate(guid, dtStart, dtEnd);
				break;
			case 251658257u:
				result = assnCntr.GetPeriodAssnActFinishDate(guid, dtStart, dtEnd);
				break;
			case 251658258u:
				result = assnCntr.GetPeriodAssnDelay(guid, dtStart, dtEnd);
				break;
			case 251658259u:
				result = assnCntr.GetPeriodAssnSchedCost(guid, dtStart, dtEnd);
				break;
			case 251658260u:
				result = assnCntr.GetPeriodAssnOvtCost(guid, dtStart, dtEnd);
				break;
			case 251658261u:
				result = assnCntr.GetPeriodAssnRemainingCost(guid, dtStart, dtEnd);
				break;
			case 251658262u:
				result = assnCntr.GetPeriodAssnRemainingOvtCost(guid, dtStart, dtEnd);
				break;
			case 251658263u:
				result = assnCntr.GetPeriodAssnActualCost(guid, dtStart, dtEnd);
				break;
			case 251658264u:
				result = assnCntr.GetPeriodAssnActualOvtCost(guid, dtStart, dtEnd);
				break;
			case 251658301u:
				result = assnCntr.GetPeriodAssnBudgetWork(guid, dtStart, dtEnd);
				break;
			case 251658302u:
				result = assnCntr.GetPeriodAssnBudgetCost(guid, dtStart, dtEnd);
				break;
			}
			break;
		}
		case 8:
		{
			bool fDirty = false;
			EngagementNode node = null;
			if (EngagementContainer.GetEngagementNodeFromContainer(this, guid, out node, out fDirty) == 0)
			{
				EngagementVersion version = node.GetVersion(EngagementDataType.Draft);
				EngagementVersion version2 = node.GetVersion(EngagementDataType.Proposed);
				EngagementVersion version3 = node.GetVersion(EngagementDataType.Committed);
				switch (pid)
				{
				case 436207636u:
					result = version.GetPeriodEngagementWork(dtStart, dtEnd);
					break;
				case 436207640u:
					result = version2.GetPeriodEngagementWork(dtStart, dtEnd);
					break;
				case 436207644u:
					result = version3.GetPeriodEngagementWork(dtStart, dtEnd);
					break;
				case 436207635u:
					result = version.GetPeriodEngagementUnits(dtStart, dtEnd);
					break;
				case 436207639u:
					result = version2.GetPeriodEngagementUnits(dtStart, dtEnd);
					break;
				case 436207643u:
					result = version3.GetPeriodEngagementUnits(dtStart, dtEnd);
					break;
				default:
					ULS.SendTraceTag(6867081u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Unsupported pid for Time Phased Engagement Read");
					break;
				}
			}
			break;
		}
		default:
			num = 134217730;
			break;
		}
		return result;
	}

	internal virtual RelTime WorkTimeBetween(ProjNode projNode, DateTime dtStart, DateTime dtEnd, ContourConst.ExceptionType exceptionType = ContourConst.ExceptionType.s_exception_type_none)
	{
		throw new NotImplementedException();
	}

	internal virtual DateTime GetDateEnd(ProjNode projNode, DateTime dtStart, RelTime durSpan, ContourConst.ExceptionType exceptionType = ContourConst.ExceptionType.s_exception_type_none)
	{
		throw new NotImplementedException();
	}

	internal virtual DateTime GetDateStart(ProjNode projNode, DateTime dtEnd, RelTime durSpan, ContourConst.ExceptionType exceptionType = ContourConst.ExceptionType.s_exception_type_none)
	{
		throw new NotImplementedException();
	}

	internal virtual DateTime GetNextStartDate(ProjNode projNode, DateTime dtStart, ContourConst.ExceptionType exceptionType = ContourConst.ExceptionType.s_exception_type_none)
	{
		throw new NotImplementedException();
	}

	internal virtual DateTime GetPrevFinishDate(ProjNode projNode, DateTime dtFinish, ContourConst.ExceptionType exceptionType = ContourConst.ExceptionType.s_exception_type_none)
	{
		throw new NotImplementedException();
	}

	internal DateTime GetDateEnd(ProjNode projNode, DateTime dtStart, RelTime durSpan, CalendarFunctionality calendarFunctionality, ContourExceptions exceptions, ref bool ranOutOfTime)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		RelTime val = durSpan;
		DateTime dateTime = dtStart;
		DateTime dateTime3;
		RelTime val3 = default(RelTime);
		while (true)
		{
			SimpleDateTimeException ex = exceptions.FindExceptionAtOrAfter(dateTime);
			if (ex == null)
			{
				DateTime dateTime2 = (ranOutOfTime ? calendarFunctionality.GetDateEnd(dateTime, val) : calendarFunctionality.GetDateEnd(dateTime, val, ref ranOutOfTime));
				if (!(dateTime2 == WinConst.s_max_date))
				{
					return dateTime2;
				}
				return GetPrevFinishDate(projNode, WinConst.s_max_availibility_date);
			}
			dateTime3 = ex.dtStart;
			if (dateTime3 < dateTime)
			{
				dateTime3 = dateTime;
			}
			RelTime val2 = WorkTimeBetween(projNode, dateTime, dateTime3);
			if (val2 >= val)
			{
				DateTime dateTime4 = (ranOutOfTime ? calendarFunctionality.GetDateEnd(dateTime, val) : calendarFunctionality.GetDateEnd(dateTime, val, ref ranOutOfTime));
				if (!(dateTime4 == WinConst.s_max_date))
				{
					return dateTime4;
				}
				return GetPrevFinishDate(projNode, WinConst.s_max_availibility_date);
			}
			val -= val2;
			DateTime dtFinish = ex.dtFinish;
			((RelTime)(ref val3))._002Ector(dtFinish - dateTime3);
			if (val3 >= val)
			{
				break;
			}
			val -= val3;
			dateTime = dtFinish;
		}
		return dateTime3 + ((RelTime)(ref val)).ToTimeSpan();
	}

	internal DateTime GetDateStart(ProjNode projNode, DateTime dtFinish, RelTime durSpan, CalendarFunctionality calendarFunctionality, ContourExceptions exceptions)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		RelTime val = durSpan;
		DateTime dateTime = dtFinish;
		DateTime dateTime2;
		RelTime val3 = default(RelTime);
		while (true)
		{
			int num = exceptions.FindExceptionAtOrBefore(dateTime.AddTicks(-1L));
			if (num == -1)
			{
				return calendarFunctionality.GetDateStart(dateTime, val);
			}
			dateTime2 = exceptions.ExceptionArray[num].dtFinish;
			if (dateTime2 > dateTime)
			{
				dateTime2 = dateTime;
			}
			RelTime val2 = WorkTimeBetween(projNode, dateTime2, dateTime);
			if (val2 >= val)
			{
				return calendarFunctionality.GetDateStart(dateTime, val);
			}
			val -= val2;
			DateTime dtStart = exceptions.ExceptionArray[num].dtStart;
			((RelTime)(ref val3))._002Ector(dateTime2 - dtStart);
			if (val3 >= val)
			{
				break;
			}
			val -= val3;
			dateTime = dtStart;
		}
		return dateTime2 - ((RelTime)(ref val)).ToTimeSpan();
	}
}
