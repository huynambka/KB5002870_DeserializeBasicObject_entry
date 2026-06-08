using System;
using System.Collections;
using System.Xml;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

public sealed class Scripter
{
	private class CreateInfo
	{
		public ObjectReference ParentReference;

		public bool AllowOverwrite;

		public CreateInfo(ObjectReference parentReference, bool allowOverwrite)
		{
			ParentReference = parentReference;
			AllowOverwrite = allowOverwrite;
		}
	}

	private class AlterInfo
	{
		public ObjectReference ObjectReference;

		public bool AllowCreate;

		public AlterInfo(ObjectReference objectReference, bool allowCreate)
		{
			ObjectReference = objectReference;
			AllowCreate = allowCreate;
		}
	}

	private Hashtable createSet = new Hashtable();

	private Hashtable alterSet = new Hashtable();

	private Hashtable deleteSet = new Hashtable();

	private Hashtable specialDeleteList = new Hashtable();

	private Hashtable alterDependents = new Hashtable();

	private Hashtable createReferences = new Hashtable();

	private Hashtable deleteDependents = new Hashtable();

	private Hashtable tmpHashtable = new Hashtable();

	private Hashtable tmpHashtable1 = new Hashtable();

	public void Script(ScriptInfo[] scripts, XmlWriter output)
	{
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bf: Expected O, but got Unknown
		//IL_0675: Unknown result type (might be due to invalid IL or missing references)
		//IL_067c: Expected O, but got Unknown
		//IL_0732: Unknown result type (might be due to invalid IL or missing references)
		//IL_0739: Expected O, but got Unknown
		//IL_082f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0836: Expected O, but got Unknown
		if (output == null)
		{
			throw new ArgumentNullException("output");
		}
		if (scripts == null)
		{
			return;
		}
		createSet.Clear();
		alterSet.Clear();
		deleteSet.Clear();
		specialDeleteList.Clear();
		alterDependents.Clear();
		createReferences.Clear();
		deleteDependents.Clear();
		int i = 0;
		for (int num = scripts.Length; i < num; i++)
		{
			ScriptInfo scriptInfo = scripts[i];
			if (scriptInfo == null)
			{
				throw new InvalidOperationException(SR.ScriptInfo_IsNull(i));
			}
			MajorObject val = scriptInfo.Object;
			if (((IMajorObject)val).ParentDatabase == null)
			{
				throw new InvalidOperationException(SR.ScriptInfo_ObjectDoesntHaveParentDatabase(i));
			}
			if (createSet.Contains(val) || alterSet.Contains(val) || deleteSet.Contains(val))
			{
				throw new InvalidOperationException(SR.ScriptInfo_ObjectAlreadyUsed(i));
			}
			if ((scriptInfo.Options & ScriptOptions.ExcludePartitions) != ScriptOptions.Default)
			{
				AddPartitionsToSpecialDeleteList(val, specialDeleteList);
			}
			if ((scriptInfo.Options & ScriptOptions.ExcludePermissions) != ScriptOptions.Default)
			{
				AddPermissionsToSpecialDeleteList(val, specialDeleteList);
			}
			if (scriptInfo.Action == ScriptAction.Create || scriptInfo.Action == ScriptAction.CreateWithAllowOverwrite)
			{
				bool allowOverwrite = scriptInfo.Action == ScriptAction.CreateWithAllowOverwrite;
				createSet.Add(val, new CreateInfo(GetParentReference((IMajorObject)val), allowOverwrite));
				createReferences.Remove(val);
				alterDependents.Remove(val);
				if (!scriptInfo.ScriptDependents)
				{
					continue;
				}
				tmpHashtable.Clear();
				val.GetCreateReferences(tmpHashtable, (scriptInfo.Options & ScriptOptions.ExcludePermissions) == 0, (scriptInfo.Options & ScriptOptions.ExcludePartitions) == 0);
				foreach (IMajorObject key in tmpHashtable.Keys)
				{
					AddCreateReference(key, allowOverwrite);
				}
				continue;
			}
			if (scriptInfo.Action == ScriptAction.Alter || scriptInfo.Action == ScriptAction.AlterWithAllowCreate)
			{
				bool allowCreate = scriptInfo.Action == ScriptAction.AlterWithAllowCreate;
				alterSet.Add(val, new AlterInfo(((IMajorObject)val).ObjectReference, allowCreate));
				createReferences.Remove(val);
				alterDependents.Remove(val);
				if (!scriptInfo.ScriptDependents)
				{
					continue;
				}
				tmpHashtable.Clear();
				foreach (IMajorObject key2 in tmpHashtable.Keys)
				{
					AddAlterDependent(key2, allowCreate);
				}
				continue;
			}
			if (scriptInfo.Action == ScriptAction.Delete)
			{
				deleteSet.Add(val, ((IMajorObject)val).ObjectReference);
				deleteDependents.Remove(val);
				createReferences.Remove(val);
				alterDependents.Remove(val);
				if (!scriptInfo.ScriptDependents)
				{
					continue;
				}
				tmpHashtable.Clear();
				tmpHashtable1.Clear();
				val.GetDropDependents(tmpHashtable, tmpHashtable1);
				foreach (IMajorObject key3 in tmpHashtable1.Keys)
				{
					if (!deleteSet.Contains(key3))
					{
						deleteDependents.Add(key3, key3.ObjectReference);
					}
				}
				foreach (IMajorObject key4 in tmpHashtable.Keys)
				{
					AddAlterDependent(key4, allowCreate: false);
				}
				continue;
			}
			throw new InvalidOperationException(SR.ScriptInfo_UnexpectedScriptAction(i, scriptInfo.Action.ToString()));
		}
		foreach (DictionaryEntry alterDependent in alterDependents)
		{
			alterSet.Add(alterDependent.Key, alterDependent.Value);
		}
		alterDependents.Clear();
		foreach (DictionaryEntry createReference in createReferences)
		{
			if (!alterSet.Contains(createReference.Key))
			{
				createSet.Add(createReference.Key, createReference.Value);
			}
		}
		createReferences.Clear();
		foreach (DictionaryEntry deleteDependent in deleteDependents)
		{
			deleteSet.Add(deleteDependent.Key, deleteDependent.Value);
		}
		deleteDependents.Clear();
		foreach (DictionaryEntry specialDelete in specialDeleteList)
		{
			if (!deleteSet.Contains(specialDelete.Key))
			{
				deleteSet.Add(specialDelete.Key, specialDelete.Value);
			}
		}
		specialDeleteList.Clear();
		ArrayList arrayList = new ArrayList();
		foreach (MajorObject key5 in createSet.Keys)
		{
			MajorObject val2 = key5;
			if (val2.HasParentsIn(createSet) || val2.HasParentsIn(alterSet) || val2.HasParentsIn(deleteSet) || deleteSet.Contains(val2))
			{
				arrayList.Add(val2);
			}
		}
		int j = 0;
		for (int count = arrayList.Count; j < count; j++)
		{
			createSet.Remove(arrayList[j]);
		}
		arrayList.Clear();
		foreach (MajorObject key6 in alterSet.Keys)
		{
			MajorObject val3 = key6;
			if (val3.HasParentsIn(createSet) || val3.HasParentsIn(alterSet) || val3.HasParentsIn(deleteSet) || deleteSet.Contains(val3))
			{
				arrayList.Add(val3);
			}
		}
		int k = 0;
		for (int count2 = arrayList.Count; k < count2; k++)
		{
			alterSet.Remove(arrayList[k]);
		}
		arrayList.Clear();
		foreach (MajorObject key7 in deleteSet.Keys)
		{
			MajorObject val4 = key7;
			if (val4.HasParentsIn(createSet) || val4.HasParentsIn(alterSet) || val4.HasParentsIn(deleteSet))
			{
				arrayList.Add(val4);
			}
		}
		int l = 0;
		for (int count3 = arrayList.Count; l < count3; l++)
		{
			deleteSet.Remove(arrayList[l]);
		}
		IMajorObject[] array = new IMajorObject[createSet.Count + alterSet.Count];
		createSet.Keys.CopyTo(array, 0);
		alterSet.Keys.CopyTo(array, createSet.Count);
		DependenciesCalculator.OrderObjects(array);
		foreach (MajorObject key8 in deleteSet.Keys)
		{
			MajorObject val5 = key8;
			((ModelComponent)val5).OwningCollection.Remove((IModelComponent)(object)val5);
		}
		int m = 0;
		for (int num2 = array.Length; m < num2; m++)
		{
			IMajorObject majorObject2 = array[m];
			if (createSet.Contains(majorObject2))
			{
				CreateInfo createInfo = (CreateInfo)createSet[majorObject2];
				AnalysisServicesClient.WriteCreate(output, createInfo.ParentReference, majorObject2, createInfo.AllowOverwrite, SerializationUtil.Utility.GetSerializer((ObjectExpansion)0));
			}
			else if (alterSet.Contains(majorObject2))
			{
				AlterInfo alterInfo = (AlterInfo)alterSet[majorObject2];
				AnalysisServicesClient.WriteAlter(output, alterInfo.ObjectReference, majorObject2, (ObjectExpansion)0, alterInfo.AllowCreate, SerializationUtil.Utility.GetSerializer((ObjectExpansion)0));
			}
		}
		foreach (ObjectReference value in deleteSet.Values)
		{
			AnalysisServicesClient.WriteDelete(output, value, ignoreFailures: false);
		}
	}

	private ObjectReference GetParentReference(IMajorObject obj)
	{
		IModelComponent parent = ((IModelComponent)obj).Parent;
		if (((parent is MajorObject) ? parent : null) is IMajorObject majorObject && !(majorObject is Server))
		{
			return majorObject.ObjectReference;
		}
		return null;
	}

	private void AddCreateReference(IMajorObject reference, bool allowOverwrite)
	{
		if (!alterSet.Contains(reference) && !createSet.Contains(reference) && !deleteDependents.Contains(reference))
		{
			if (!(createReferences[reference] is CreateInfo createInfo))
			{
				createReferences.Add(reference, new CreateInfo(GetParentReference(reference), allowOverwrite));
			}
			else if (allowOverwrite)
			{
				createInfo.AllowOverwrite = true;
			}
		}
	}

	private void AddAlterDependent(IMajorObject dependent, bool allowCreate)
	{
		if (!alterSet.Contains(dependent) && !createSet.Contains(dependent) && !deleteDependents.Contains(dependent))
		{
			if (!(alterDependents[dependent] is AlterInfo alterInfo))
			{
				alterDependents.Add(dependent, new AlterInfo(dependent.ObjectReference, allowCreate));
			}
			else if (allowCreate)
			{
				alterInfo.AllowCreate = true;
			}
		}
	}

	private void AddPartitionsToSpecialDeleteList(MajorObject obj, Hashtable specialDeleteList)
	{
	}

	private void AddPermissionsToSpecialDeleteList(MajorObject obj, Hashtable specialDeleteList)
	{
	}

	private ScriptInfo[] CreateScriptInfos(MajorObject[] objects, ScriptAction action, bool scriptDependents)
	{
		if (objects == null)
		{
			return null;
		}
		int num = 0;
		int i = 0;
		for (int num2 = objects.Length; i < num2; i++)
		{
			if (objects[i] != null)
			{
				num++;
			}
		}
		if (num == 0)
		{
			return null;
		}
		ScriptInfo[] array = new ScriptInfo[num];
		int j = 0;
		int num3 = 0;
		for (int num4 = objects.Length; j < num4; j++)
		{
			if (objects[j] != null)
			{
				array[num3++] = new ScriptInfo(objects[j], action, ScriptOptions.Default, scriptDependents);
			}
		}
		return array;
	}

	public void ScriptCreate(MajorObject[] objects, XmlWriter output, bool scriptDependents)
	{
		Script(CreateScriptInfos(objects, ScriptAction.Create, scriptDependents), output);
	}

	public void ScriptAlter(MajorObject[] objects, XmlWriter output, bool scriptDependents)
	{
		Script(CreateScriptInfos(objects, ScriptAction.Alter, scriptDependents), output);
	}

	public void ScriptDelete(MajorObject[] objects, XmlWriter output, bool scriptDependents)
	{
		Script(CreateScriptInfos(objects, ScriptAction.Delete, scriptDependents), output);
	}

	public static void WriteStartBatch(XmlWriter xmlWriter, bool transaction, bool processAffectedObjects)
	{
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		xmlWriter.WriteStartElement("Batch", "http://schemas.microsoft.com/analysisservices/2003/engine");
		if (!transaction)
		{
			xmlWriter.WriteAttributeString("Transaction", XmlConvert.ToString(transaction));
		}
		if (processAffectedObjects)
		{
			xmlWriter.WriteAttributeString("ProcessAffectedObjects", XmlConvert.ToString(processAffectedObjects));
		}
	}

	public static void WriteStartBatch(XmlWriter xmlWriter, bool transaction)
	{
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		xmlWriter.WriteStartElement("Batch", "http://schemas.microsoft.com/analysisservices/2003/engine");
		if (!transaction)
		{
			xmlWriter.WriteAttributeString("Transaction", XmlConvert.ToString(transaction));
		}
	}

	public static void WriteEndBatch(XmlWriter xmlWriter)
	{
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		xmlWriter.WriteEndElement();
	}

	public static void WriteStartParallel(XmlWriter xmlWriter)
	{
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		xmlWriter.WriteStartElement("Parallel", "http://schemas.microsoft.com/analysisservices/2003/engine");
	}

	public static void WriteEndParallel(XmlWriter xmlWriter)
	{
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		xmlWriter.WriteEndElement();
	}

	public static void WriteCreate(XmlWriter xmlWriter, IMajorObject parent, IMajorObject obj, bool fullExpanded, bool allowOverwrite)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		ObjectExpansion expansion = (ObjectExpansion)(!fullExpanded);
		AnalysisServicesClient.WriteCreate(xmlWriter, parent, obj, expansion, allowOverwrite, SerializationUtil.Utility.GetSerializer(expansion));
	}

	public static void WriteAlter(XmlWriter xmlWriter, IMajorObject obj, bool fullExpanded, bool allowCreate)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		ObjectExpansion expansion = (ObjectExpansion)(!fullExpanded);
		AnalysisServicesClient.WriteAlter(xmlWriter, obj, (ObjectExpansion)(!fullExpanded), allowCreate, SerializationUtil.Utility.GetSerializer(expansion));
	}

	public static void WriteRenameDimension(XmlWriter xmlWriter, Dimension dimension, string name, FixUpExpressions fixupExpressions)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		if (dimension.ParentOrNull == null)
		{
			throw new InvalidOperationException(SR.ScriptInfo_ErrorObjectDoesntHaveParentDatabase(((object)dimension).GetType().Name, ((NamedComponent)dimension).Name));
		}
		AnalysisServicesClient.WriteRenameTable(xmlWriter, ((NamedComponent)dimension.Parent).ID, ((NamedComponent)dimension).ID, name, fixupExpressions);
	}

	public static void WriteRenameDimensionAttribute(XmlWriter xmlWriter, DimensionAttribute dimensionAttribute, string name, FixUpExpressions fixupExpressions)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		if (dimensionAttribute.ParentDatabaseOrNull == null)
		{
			throw new InvalidOperationException(SR.ScriptInfo_ErrorObjectDoesntHaveParentDatabase(((object)dimensionAttribute).GetType().Name, ((NamedComponent)dimensionAttribute).Name));
		}
		AnalysisServicesClient.WriteRenameTableColumn(xmlWriter, ((NamedComponent)dimensionAttribute.ParentDatabase).ID, ((NamedComponent)dimensionAttribute.Parent).ID, ((NamedComponent)dimensionAttribute).ID, name, fixupExpressions);
	}

	public static void WriteRenameScriptMeasure(XmlWriter xmlWriter, Dimension dimension, string scriptMeasureName, string newname, FixUpExpressions fixupExpressions)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		if (dimension.ParentOrNull == null)
		{
			throw new InvalidOperationException(SR.ScriptInfo_ErrorObjectDoesntHaveParentDatabase(((object)dimension).GetType().Name, ((NamedComponent)dimension).Name));
		}
		AnalysisServicesClient.WriteRenameScriptMeasure(xmlWriter, ((NamedComponent)dimension.Parent).ID, ((NamedComponent)dimension).ID, scriptMeasureName, newname, fixupExpressions);
	}

	public static void WriteDelete(XmlWriter xmlWriter, IMajorObject obj, bool ignoreFailures)
	{
		AnalysisServicesClient.WriteDelete(xmlWriter, obj, ignoreFailures);
	}

	public static void WriteDelete(XmlWriter xmlWriter, ObjectReference obj, bool ignoreFailures)
	{
		AnalysisServicesClient.WriteDelete(xmlWriter, obj, ignoreFailures);
	}

	public static void WriteProcess(XmlWriter xmlWriter, IMajorObject obj, ProcessType type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		AnalysisServicesClient.WriteProcess(xmlWriter, obj, type, null, null, (WriteBackTableCreation)2, SerializationUtil.Utility.GetSerializer(writeMajorChildren: true, writeReadOnlyProperties: true));
	}

	public static void WriteProcess(XmlWriter xmlWriter, IMajorObject obj, ProcessType type, WriteBackTableCreation writebackOption)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		AnalysisServicesClient.WriteProcess(xmlWriter, obj, type, null, null, writebackOption, SerializationUtil.Utility.GetSerializer(writeMajorChildren: true, writeReadOnlyProperties: true));
	}
}
