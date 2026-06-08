using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Formula;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class SWPFormulaDataProvider : BasicParserFormulaDataProvider, IFormulaDataProvider, IFieldEvaluator, IParserFormulaDataProvider
{
	private class CalendarData
	{
		public CalendarDescription calDesc;

		public BasicCalendar calInfo;
	}

	private Dictionary<Guid, List<Guid>> taskChildren = new Dictionary<Guid, List<Guid>>();

	private Dictionary<Guid, uint> numTaskLeafDescendants = new Dictionary<Guid, uint>();

	private Dictionary<int, Expression> formulas = new Dictionary<int, Expression>();

	private Dictionary<FormulaFieldInfo, object> dataForRecalc = new Dictionary<FormulaFieldInfo, object>();

	private HashSet<FormulaFieldInfo> fieldsToRecalc = new HashSet<FormulaFieldInfo>();

	private Dictionary<int, HashSet<int>> formulaFields = new Dictionary<int, HashSet<int>>();

	private Dictionary<int, HashSet<Guid>> formulaNodes = new Dictionary<int, HashSet<Guid>>();

	private TextConverter textConv = new TextConverter(new TranslationFormulaDataProvider.HardwiredEnglishCultureProvider());

	private Dictionary<int, CustomFieldDescription> customFieldDescs = new Dictionary<int, CustomFieldDescription>();

	private Dictionary<uint, Dictionary<Guid, object>> lookupTableValues = new Dictionary<uint, Dictionary<Guid, object>>();

	private Dictionary<FormulaFieldInfo, object> setValues = new Dictionary<FormulaFieldInfo, object>();

	private Dictionary<string, CalendarData> calendarNameIndex = new Dictionary<string, CalendarData>();

	private List<CalendarDescription> allCalendars = new List<CalendarDescription>();

	private CalendarData standardCalendarDesc;

	private DayInfo[] defaultWeek = (DayInfo[])(object)new DayInfo[7];

	private IPlatformContext _context;

	private static int[] entityIds = new int[3] { 4, 3, 2 };

	public TextConverter TextConverter => textConv;

	public int DefaultDurationUnits
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public SWPFormulaDataProvider(IPlatformContext context, FormulaRecalcRequest formulaRequest)
	{
		_context = context;
		textConv.SetCurrency("USD");
		InitTaskChildren(formulaRequest);
		InitTaskLeafDescendants(formulaRequest);
		InitCustomFieldDescriptions(formulaRequest);
		InitLookupTableDescriptions(formulaRequest);
		InitDataForRecalc(formulaRequest);
		InitValuesToEvaluate(formulaRequest);
		InitCalendars(formulaRequest);
	}

	private void InitValuesToEvaluate(FormulaRecalcRequest formulaRequest)
	{
		if (formulaRequest.valuesToEvaluate == null)
		{
			return;
		}
		ULS.SendTraceTag(2380183u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Going to recompute {0} formula values", formulaRequest.valuesToEvaluate.Count);
		foreach (SingleDataChange item in formulaRequest.valuesToEvaluate)
		{
			try
			{
				if (!formulaFields.TryGetValue((int)item.entityType, out var value))
				{
					value = (formulaFields[(int)item.entityType] = new HashSet<int>());
				}
				value.Add((int)item.PID);
				if (IsSummaryGraphicalIndicator(item.PID, out var taskGIPid))
				{
					value.Add(taskGIPid);
					if (!customFieldDescs.ContainsKey(taskGIPid))
					{
						customFieldDescs[taskGIPid] = customFieldDescs[(int)item.PID];
					}
				}
				if (!formulaNodes.TryGetValue((int)item.entityType, out var value2))
				{
					value2 = (formulaNodes[(int)item.entityType] = new HashSet<Guid>());
				}
				value2.Add(item.row);
				fieldsToRecalc.Add(new FormulaFieldInfo
				{
					EntityId = (int)item.entityType,
					NodeUid = item.row,
					FieldId = item.PID
				});
			}
			catch
			{
				ULS.SendTraceTag(2115264u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Failed to initialize values to evaluate. PID {0} -- ElemUid {1} -- Entity {2} -- Value {3} -- IsSimple {4}", item.PID, item.row, item.entityType, PIIUtility.FormatForPIIScrub(item.data.ToString()), item.data.Simple);
				throw;
			}
		}
	}

	private static bool IsSummaryGraphicalIndicator(uint pid, out int taskGIPid)
	{
		if ((pid & 0x40000000) != 0)
		{
			taskGIPid = (int)(pid & 0xBFFFFFFFu) | int.MinValue;
			return true;
		}
		if ((pid & 0x20000000) != 0)
		{
			taskGIPid = (int)(pid & 0xDFFFFFFFu) | int.MinValue;
			return true;
		}
		taskGIPid = 0;
		return false;
	}

	private void InitDataForRecalc(FormulaRecalcRequest formulaRequest)
	{
		if (formulaRequest.dataForRecalc == null || formulaRequest.dataForRecalc.changes == null)
		{
			return;
		}
		foreach (SingleDataChange change in formulaRequest.dataForRecalc.changes)
		{
			try
			{
				Entity entityFromEntityType = EngineUtil.GetEntityFromEntityType(change.entityType);
				Property prop = entityFromEntityType.GetProperty((int)change.PID);
				bool flag = false;
				if (prop != null)
				{
					goto IL_008e;
				}
				if (change.entityType != EntityType.Project)
				{
					prop = EntityCollection.Entities.ProjectEntity.GetProperty((int)change.PID);
				}
				if (prop != null)
				{
					goto IL_008e;
				}
				flag = CustomFields.IsEnterpriseCustomField((int)change.PID);
				if (flag)
				{
					goto IL_008e;
				}
				goto end_IL_003a;
				IL_008e:
				if (flag)
				{
					if (!customFieldDescs.TryGetValue((int)change.PID, out var value))
					{
						ULS.SendTraceTag(841569u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Missing description for custom field! {0}", change.PID);
						continue;
					}
					object obj = change.data.GetData();
					if (value.lookupTableUid == Guid.Empty && obj != null)
					{
						switch ((CustomField.Type)value.fieldType)
						{
						case CustomField.Type.DATE:
						case CustomField.Type.FINISHDATE:
						{
							long num = (long)obj;
							obj = ((num == -1) ? null : ((object)Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetDateTime((uint)num)));
							break;
						}
						case CustomField.Type.DURATION:
							obj = (int)(long)obj / 10;
							break;
						case CustomField.Type.COST:
							obj = (double)obj / 100.0;
							break;
						}
					}
					else if (value.lookupTableUid != Guid.Empty && change.data is LookUpTableValue)
					{
						obj = change.data;
					}
					dataForRecalc.Add(new FormulaFieldInfo
					{
						EntityId = (int)change.entityType,
						NodeUid = change.row,
						FieldId = change.PID
					}, obj);
				}
				else if (change.data.Simple)
				{
					ExtractFromSimpleValue(change, prop);
				}
				else if (change.data is DateValue || change.data is Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.DurationValue)
				{
					ExtractFromDateOrDurationValue(change, entityFromEntityType, ref prop);
				}
				end_IL_003a:;
			}
			catch
			{
				ULS.SendTraceTag(2115265u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Failed to initialize data for recalc. PID {0} -- ElemUid {1} -- Entity {2} -- Value {3} -- IsSimple {4}", change.PID, change.row, change.entityType, PIIUtility.FormatForPIIScrub(change.data.ToString()), change.data.Simple);
				throw;
			}
		}
	}

	private void ExtractFromSimpleValue(SingleDataChange change, Property prop)
	{
		object data = change.data.GetData();
		data = ConvertWinProjDataToCustomFieldEvaluation(prop, data);
		dataForRecalc.Add(new FormulaFieldInfo
		{
			EntityId = (int)change.entityType,
			NodeUid = change.row,
			FieldId = change.PID
		}, data);
	}

	private void ExtractFromDateOrDurationValue(SingleDataChange change, Entity entity, ref Property prop)
	{
		if (change.entityType != EntityType.Task)
		{
			return;
		}
		Property property = prop;
		if (!WinProjProjectData.IsFreeformBaselineProperty(prop.WinprojPid))
		{
			string text = ManualFieldUtil.ManKeyToTextKey(prop.DatabaseColumnName);
			property = entity.GetProperty("MSP_TASKS." + text);
			if (property == null)
			{
				return;
			}
		}
		else
		{
			int pid = WinProjProjectData.ConvertBaselineFreeformPidToScheduled(prop.WinprojPid);
			prop = entity.GetProperty(pid);
		}
		string text2 = ((change.data is Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.DurationValue) ? (change.data as Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.DurationValue).text : (change.data as DateValue).text);
		long num = ((change.data is Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.DurationValue) ? (change.data as Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.DurationValue).data : (change.data as DateValue).data);
		if (text2 != null)
		{
			dataForRecalc.Add(new FormulaFieldInfo
			{
				EntityId = (int)change.entityType,
				NodeUid = change.row,
				FieldId = (uint)property.WinprojPid
			}, text2);
		}
		else
		{
			object value = ConvertWinProjDataToCustomFieldEvaluation(prop, num);
			dataForRecalc.Add(new FormulaFieldInfo
			{
				EntityId = (int)change.entityType,
				NodeUid = change.row,
				FieldId = (uint)property.WinprojPid
			}, value);
		}
	}

	private void InitCustomFieldDescriptions(FormulaRecalcRequest formulaRequest)
	{
		if (formulaRequest.cfDescriptions == null)
		{
			return;
		}
		BasicParseInfoProvider parseInfo = new BasicParseInfoProvider(CultureInfo.InvariantCulture);
		ExpressionParser expressionParser = new ExpressionParser(this, parseInfo, textConv);
		foreach (CustomFieldDescription cfDescription in formulaRequest.cfDescriptions)
		{
			try
			{
				if (cfDescription.formula == null)
				{
					continue;
				}
				Expression expression = null;
				try
				{
					int propId = (int)(cfDescription.customFieldPid & 0x1FFFFFFF);
					expression = expressionParser.Parse(GetEntityTypeFromPropId(propId), cfDescription.formula);
					formulas.Add((int)cfDescription.customFieldPid, expression);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(841601u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Failed to parse formula: {0} -- PID {1}", cfDescription.formula, cfDescription.customFieldPid);
					ULS.SendTraceTag(841602u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "{0}", ex);
					if (!(ex is FormulaException))
					{
						throw;
					}
				}
			}
			catch
			{
				ULS.SendTraceTag(2115266u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Failed to Initialize Custom Field {0} -- Entity {1} -- FieldType {2} -- Formula {3} -- LookupTable {4} -- Rollup {5} -- Calendar {6} -- ComputeOnLoad {7}", cfDescription.customFieldPid, cfDescription.entityType, cfDescription.fieldType, cfDescription.formula, cfDescription.lookupTableUid, cfDescription.rollupType, cfDescription.usesCalendars, cfDescription.computeOnLoad);
				throw;
			}
		}
		customFieldDescs = formulaRequest.cfDescriptions.ToDictionary((CustomFieldDescription t) => (int)t.customFieldPid);
	}

	private void InitLookupTableDescriptions(FormulaRecalcRequest formulaRequest)
	{
		if (formulaRequest.ltDescriptions == null)
		{
			return;
		}
		foreach (LookupTableDescription ltDescription in formulaRequest.ltDescriptions)
		{
			Dictionary<Guid, object> dictionary = new Dictionary<Guid, object>();
			if (ltDescription.itemUids == null)
			{
				continue;
			}
			if (!customFieldDescs.TryGetValue((int)ltDescription.lookupTablePid, out var value))
			{
				ULS.SendTraceTag(1975711u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "We have a lookup table {0} without a custom field", ltDescription.lookupTablePid);
				continue;
			}
			Guid[] array = ltDescription.itemUids.ToArray();
			BaseValue[] array2 = ltDescription.itemValues.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (value.fieldType == 4)
				{
					uint winProjDateTime = (uint)(long)array2[i].GetData();
					dictionary[array[i]] = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetDateTime(winProjDateTime);
				}
				else
				{
					dictionary[array[i]] = array2[i].GetData();
				}
			}
			lookupTableValues.Add(ltDescription.lookupTablePid, dictionary);
		}
	}

	private void InitTaskChildren(FormulaRecalcRequest formulaRequest)
	{
		if (formulaRequest.taskChildren == null)
		{
			return;
		}
		taskChildren = formulaRequest.taskChildren.ToDictionary((TaskChildren entry) => entry.taskUid, (TaskChildren entry) => (entry.childrenList != null) ? new List<Guid>(entry.childrenList) : new List<Guid>());
		if (!formulaNodes.TryGetValue(4, out var nodeList))
		{
			formulaNodes[4] = (nodeList = new HashSet<Guid>());
		}
		taskChildren.Apply(delegate(KeyValuePair<Guid, List<Guid>> childrenEntry)
		{
			nodeList.Add(childrenEntry.Key);
			childrenEntry.Value.Apply(delegate(Guid child)
			{
				nodeList.Add(child);
			});
		});
	}

	private void InitTaskLeafDescendants(FormulaRecalcRequest formulaRequest)
	{
		if (formulaRequest.leafDescendantsData != null)
		{
			numTaskLeafDescendants = formulaRequest.leafDescendantsData.ToDictionary((TaskLeafDescendantsInfo entry) => entry.taskUid, (TaskLeafDescendantsInfo entry) => entry.leafDescendantsCount);
		}
	}

	private void InitCalendars(FormulaRecalcRequest formulaRequest)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		if (formulaRequest.calDescriptions == null)
		{
			return;
		}
		allCalendars = formulaRequest.calDescriptions.ToList();
		foreach (CalendarDescription calDescription in formulaRequest.calDescriptions)
		{
			if (!string.IsNullOrEmpty(calDescription.name) && !calendarNameIndex.ContainsKey(calDescription.name))
			{
				CalendarData calendarData = new CalendarData();
				calendarData.calDesc = calDescription;
				calendarData.calInfo = null;
				CalendarData value = calendarData;
				if (calDescription.isStandard)
				{
					standardCalendarDesc = value;
				}
				calendarNameIndex[calDescription.name] = value;
			}
		}
		if (formulaRequest.defaultCalendar == null)
		{
			ULS.SendTraceTag(1931085u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Default calendar was not sent!");
			return;
		}
		ByteArray val = new ByteArray(formulaRequest.defaultCalendar.ToArray());
		defaultWeek = WebProjDataReader.ReadStandardWeek(val);
	}

	private object ConvertWinProjDataToCustomFieldEvaluation(Property prop, object data)
	{
		if (WinProjProjectData.IsFreeformBaselineProperty(prop.WinprojPid) && !(data is string))
		{
			int pid = WinProjProjectData.ConvertBaselineFreeformPidToScheduled(prop.WinprojPid);
			Property property = EntityCollection.Entities.TaskEntity.GetProperty(pid);
			if (property != null)
			{
				prop = property;
			}
		}
		object obj = Project.ConvertWinProjDataToJSSerializer(prop, data);
		switch (prop.Type)
		{
		case PropertyType.DurationEng96:
			obj = (int)obj / 10;
			break;
		case PropertyType.WorkEng96:
			obj = (double)obj / 1000.0;
			break;
		}
		return obj;
	}

	public override int GetEntityTypeFromPropId(int propId)
	{
		if (CustomFields.IsFormulaReferenceableTaskField(propId))
		{
			return 4;
		}
		if (CustomFields.IsFormulaReferenceableResourceField(propId))
		{
			return 3;
		}
		if (CustomFields.IsFormulaReferenceableProjectField(propId))
		{
			return 2;
		}
		ULS.SendTraceTag(17180621u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Entity type cannot be determined for pid used in a formula. [PID={0}]", propId);
		return -1;
	}

	public IEnumerable<int> EntityIds()
	{
		return entityIds;
	}

	public IEnumerable<int> FormulaFields(int entityId)
	{
		if (!formulaFields.TryGetValue(entityId, out var value))
		{
			return null;
		}
		return value;
	}

	public IEnumerable<int> FormulaFields(int entityId, bool includeNonFormulaGIFields)
	{
		IEnumerable<int> enumerable = FormulaFields(entityId);
		if (enumerable != null && includeNonFormulaGIFields)
		{
			return enumerable.Where((int t) => (int.MinValue & t) != 0);
		}
		return enumerable;
	}

	public FieldType FormulaFieldType(int entityId, int fieldId)
	{
		if (customFieldDescs.TryGetValue(fieldId, out var value))
		{
			return FieldTypeConverter.ConvertCustomFieldType((CustomField.Type)value.fieldType);
		}
		throw new PcsManagerException($"We missed description for a custom field! fieldId = {fieldId}");
	}

	public Expression GetFormula(int entityId, int fieldId)
	{
		if (formulas.TryGetValue(fieldId, out var value))
		{
			return value;
		}
		return null;
	}

	public void SetData(int entityId, Guid nodeId, int fieldId, object value)
	{
		FormulaFieldInfo key = new FormulaFieldInfo
		{
			EntityId = entityId,
			NodeUid = nodeId,
			FieldId = (uint)fieldId
		};
		if (!customFieldDescs.TryGetValue(fieldId, out var value2) || value2.lookupTableUid == Guid.Empty)
		{
			dataForRecalc[key] = value;
		}
		setValues[key] = value;
	}

	public IEnumerable<Guid> FormulaNodes(int entityId)
	{
		if (!formulaNodes.TryGetValue(entityId, out var value))
		{
			return null;
		}
		return value;
	}

	public bool UsesFormula(int entityId, Guid nodeId, int fieldId)
	{
		FormulaFieldInfo item = new FormulaFieldInfo
		{
			EntityId = entityId,
			NodeUid = nodeId,
			FieldId = (uint)fieldId
		};
		return fieldsToRecalc.Contains(item);
	}

	public bool UsesSummaryNodes(int entityId)
	{
		throw new NotImplementedException();
	}

	public bool IsSummaryNode(int entityId, Guid nodeId)
	{
		if (entityId == 4)
		{
			return taskChildren.ContainsKey(nodeId);
		}
		return false;
	}

	public Guid GetTopLevelSummaryNode(int entityId)
	{
		throw new NotImplementedException();
	}

	public Guid[] GetChildNodes(int entityId, Guid nodeId)
	{
		if (entityId == 4 && taskChildren.ContainsKey(nodeId))
		{
			return taskChildren[nodeId].ToArray();
		}
		return new Guid[0];
	}

	public Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType GetRollupType(int entityId, int fieldId)
	{
		if (customFieldDescs.TryGetValue(fieldId, out var value))
		{
			if ((fieldId & 0xE0000000u) != 0)
			{
				return Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType.Formula;
			}
			Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType serverRollUpType = EngineUtil.GetServerRollUpType(value.rollupType);
			if (value.fieldType == 17)
			{
				switch (serverRollUpType)
				{
				case Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType.Maximum:
					return Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType.Or;
				case Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType.Minimum:
					return Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType.And;
				}
			}
			return serverRollUpType;
		}
		throw new PcsManagerException($"We missed description for a custom field! fieldId = {fieldId}");
	}

	public int GetNumDescendants(Guid taskUid)
	{
		if (!numTaskLeafDescendants.ContainsKey(taskUid))
		{
			throw new PcsManagerException($"We missed the descendants count for task {taskUid}");
		}
		return (int)numTaskLeafDescendants[taskUid];
	}

	public IPlatformContext GetPlatformContext()
	{
		return _context;
	}

	public object GetData(int entityId, Guid nodeId, int fieldId)
	{
		FormulaFieldInfo key = new FormulaFieldInfo
		{
			EntityId = ((entityId == 2) ? 4 : entityId),
			NodeUid = nodeId,
			FieldId = (uint)fieldId
		};
		if (dataForRecalc.TryGetValue(key, out var value))
		{
			if (value != null && customFieldDescs.TryGetValue(fieldId, out var value2) && value2.lookupTableUid != Guid.Empty)
			{
				if (!lookupTableValues.ContainsKey(value2.customFieldPid))
				{
					throw new PcsManagerException($"We missed the lookup table definition! Entity = {entityId} -- Node = {nodeId} -- Field = {fieldId} -- LTUid {value2.lookupTableUid}");
				}
				if (value is Guid)
				{
					return null;
				}
				LookUpTableValue lookUpTableValue = (LookUpTableValue)value;
				if (lookUpTableValue.data == null || lookUpTableValue.data.Count == 0 || lookUpTableValue.data.ElementAt(0) == Guid.Empty)
				{
					_context.Error.SendTraceTag(2487882u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.High, "LookupTableValue is null or empty for entry: Entity = {0} -- Node = {1} -- Field = {2} -- LTUid {3}", entityId, nodeId, fieldId, value2.lookupTableUid);
					return null;
				}
				StringBuilder stringBuilder = new StringBuilder();
				foreach (Guid datum in lookUpTableValue.data)
				{
					if (!lookupTableValues[value2.customFieldPid].ContainsKey(datum))
					{
						throw new PcsManagerException($"We missed the lookup table value! Entity = {entityId} -- Node = {nodeId} -- Field = {fieldId} -- LTUid {value2.lookupTableUid} -- LTValue {datum}");
					}
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(_context.LocaleCulture.TextInfo.ListSeparator);
					}
					object obj = lookupTableValues[value2.customFieldPid][datum];
					switch ((CustomField.Type)value2.fieldType)
					{
					case CustomField.Type.COST:
						obj = (double)obj / 100.0;
						break;
					case CustomField.Type.DURATION:
						obj = (long)obj / 10;
						break;
					}
					if (lookUpTableValue.data.Count == 1)
					{
						return obj;
					}
					stringBuilder.AppendFormat("{0}", obj.ToString());
				}
				return stringBuilder.ToString();
			}
			return value;
		}
		throw new PcsManagerException($"We missed data! Entity = {entityId} -- Node = {nodeId} -- Field = {fieldId}");
	}

	public BasicCalendar GetCalendar(string name)
	{
		if (calendarNameIndex.TryGetValue(name, out var value))
		{
			return GetCalendar(value);
		}
		return null;
	}

	public BasicCalendar GetBasicStandardCalendar()
	{
		return GetCalendar(standardCalendarDesc);
	}

	private BasicCalendar GetCalendar(CalendarData calData)
	{
		if (calData.calInfo == null)
		{
			calData.calInfo = (BasicCalendar)(object)BuildCalendar(calData.calDesc);
		}
		return calData.calInfo;
	}

	private CalendarExternalData BuildCalendar(CalendarDescription calDesc)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected O, but got Unknown
		if (calDesc == null)
		{
			return null;
		}
		CalendarBuilder val = new CalendarBuilder();
		byte[] array = ((calDesc.calInfo == null) ? new byte[0] : calDesc.calInfo.ToArray());
		ByteArray val2 = new ByteArray(array);
		val.Name = calDesc.name;
		val.Guid = calDesc.guid;
		WebProjDataReader.GetCalendarInfo(val2, val);
		if (calDesc.baseCalGuid != Guid.Empty)
		{
			CalendarDescription calendarDescription = allCalendars.FirstOrDefault((CalendarDescription cal) => cal.guid == calDesc.baseCalGuid);
			if (calendarDescription == null)
			{
				ULS.SendTraceTag(1931086u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Medium, "Missing base calendar {0} for calendar {1} -- {2}", calDesc.baseCalGuid, calDesc.name, calDesc.guid);
			}
			else
			{
				val.BaseCalendar = BuildCalendar(calendarDescription);
			}
		}
		CalendarExternalData val3 = val.ToCalendar();
		if (calDesc.baseCalGuid == Guid.Empty)
		{
			val = new CalendarBuilder();
			val.Name = calDesc.name;
			val.Guid = calDesc.guid;
			StandardWeekWorkDefinition standardWeek = ((BasicCalendar)val3).StandardWeek;
			for (int num = 0; num < 7; num++)
			{
				DayInfo val4 = ((standardWeek == null) ? null : ((WorkDefinition)standardWeek).GetDayInfo(num));
				if (val4 == null)
				{
					val4 = defaultWeek[num];
				}
				val.SetStandardDay(num, val4);
			}
			val.AddExceptions(((BasicCalendar)val3).GetExceptions());
			val.AddStandardWeekSpans(((BasicCalendar)val3).GetStandardWeekSpans());
			val3 = val.ToCalendar();
		}
		return val.ToCalendar();
	}

	public int GetProjectFirstDayOfWeek()
	{
		return 0;
	}

	public IDictionary<FormulaFieldInfo, object> GetFormulaResults()
	{
		return setValues;
	}

	public CustomFieldDescription GetCustomFieldDescription(int pid)
	{
		if (customFieldDescs.TryGetValue(pid, out var value))
		{
			return value;
		}
		return null;
	}
}
