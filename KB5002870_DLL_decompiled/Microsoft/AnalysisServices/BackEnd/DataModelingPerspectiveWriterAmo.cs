using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Microsoft.AnalysisServices.BackEnd;

internal class DataModelingPerspectiveWriterAmo : IDataModelingPerspectiveWriter
{
	private const string EMPTY_HIERARCHY_NAMES = "PerspectiveEmptyHierarchyNames";

	private const string EMPTY_HIERARCHIES_PROPERTY_NAME = "EmptyHierarchyNames";

	private const char EMPTY_HIERARCHY_NAMES_DELIMITER = ',';

	private const string PERSPECTIVE_NAME_PROPERTY_NAME = "Name";

	private const string PERSPECTIVE_NODE_NAME = "Perspective";

	private const string TABLE_NAME_PROPERTY_NAME = "Name";

	private const string TABLE_NODE_NAME = "Table";

	private const string TABLE_NODES_ROOT_NAME = "Tables";

	private DataModelingSandbox _sandbox;

	public void Write(DataModelingSandbox sandbox)
	{
		if (sandbox == null)
		{
			throw new ArgumentNullException("sandbox");
		}
		_sandbox = sandbox;
		if (((DataModelingSandboxAmo)_sandbox.Impl).Cube == null)
		{
			return;
		}
		PerspectiveCollection perspectives = ((DataModelingSandboxAmo)_sandbox.Impl).Cube.Perspectives;
		((ModelComponentCollection)perspectives).Clear();
		foreach (DataModelingPerspective perspective in _sandbox.Perspectives)
		{
			Perspective val = BuildAMOPerspective(perspective);
			perspective.Translations.CopyTo(val.Translations);
			perspectives.Add(val);
		}
		WriteEmptyHierarchiesSerialization();
		((DataModelingSandboxAmo)_sandbox.Impl).UpdateServerObject((MajorObject)(object)((DataModelingSandboxAmo)_sandbox.Impl).Cube, (UpdateOptions)1);
	}

	private Perspective BuildAMOPerspective(DataModelingPerspective perspective)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		Perspective val = new Perspective(perspective.Name);
		((NamedComponent)val).Description = perspective.Description;
		if (_sandbox.Tables.Count > 0 && !perspective.OfType<IDataModelingObjectReference<DataModelingMeasure>>().Any())
		{
			WriteDefaultMeasureReference(val);
		}
		foreach (IDataModelingObjectReference item in perspective)
		{
			if (!IsReferenceEmptyHierarchy(item, out var _) && item.IsValid(_sandbox))
			{
				WriteReference(item, val);
			}
		}
		return val;
	}

	private Dictionary<string, IEnumerable<DataModelingHierarchy>> GetTableEmptyHierarchiesMappings(DataModelingPerspective perspective)
	{
		Dictionary<string, IEnumerable<DataModelingHierarchy>> dictionary = new Dictionary<string, IEnumerable<DataModelingHierarchy>>();
		foreach (IDataModelingObjectReference item in perspective)
		{
			if (IsReferenceEmptyHierarchy(item, out var emptyHierachy))
			{
				IEnumerable<DataModelingHierarchy> value = null;
				if (!dictionary.TryGetValue(emptyHierachy.TableName, out value))
				{
					value = new List<DataModelingHierarchy>();
				}
				((List<DataModelingHierarchy>)value).Add(emptyHierachy);
				dictionary[emptyHierachy.TableName] = value;
			}
		}
		return dictionary;
	}

	private bool IsReferenceEmptyHierarchy(IDataModelingObjectReference reference, out DataModelingHierarchy emptyHierachy)
	{
		emptyHierachy = null;
		if (!(reference is IDataModelingObjectReference<DataModelingHierarchy> dataModelingObjectReference))
		{
			return false;
		}
		DataModelingHierarchy dataModelingHierarchy = dataModelingObjectReference.Resolve(_sandbox);
		if (dataModelingHierarchy.Levels.Any())
		{
			emptyHierachy = dataModelingHierarchy;
			return true;
		}
		return false;
	}

	private void WriteColumnReference(IDataModelingObjectReference<DataModelingColumn> columnRef, Perspective p)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		DataModelingColumnAmo dataModelingColumnAmo = (DataModelingColumnAmo)columnRef.Resolve(_sandbox);
		string iD = ((NamedComponent)dataModelingColumnAmo.Table.Dimension).ID;
		PerspectiveDimension val = (p.Dimensions.Contains(iD) ? p.Dimensions[iD] : p.Dimensions.Add(iD));
		PerspectiveAttribute val2 = new PerspectiveAttribute(((NamedComponent)dataModelingColumnAmo.Attribute).ID);
		val.Attributes.Add(val2);
	}

	private void WriteDefaultMeasureReference(Perspective p)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		if (_sandbox.IsTabularMetadata)
		{
			throw new TabularNotSupportedException("WriteDefaultMeasureReference");
		}
		DataModelingSandboxAmo dataModelingSandboxAmo = (DataModelingSandboxAmo)_sandbox.Impl;
		PerspectiveCalculation val = new PerspectiveCalculation();
		val.Name = string.Format(CultureInfo.InvariantCulture, "[Measures].[{0}]", dataModelingSandboxAmo.DefaultMeasureName);
		val.Type = (PerspectiveCalculationType)0;
		p.Calculations.Add(val);
	}

	private void WriteEmptyHierarchiesSerialization()
	{
		if (_sandbox.IsTabularMetadata)
		{
			throw new TabularNotSupportedException("WriteEmptyHierarchiesSerialization");
		}
		DataModelingSandboxAmo dataModelingSandboxAmo = (DataModelingSandboxAmo)_sandbox.Impl;
		((ModelComponent)dataModelingSandboxAmo.Cube).Annotations.Remove("PerspectiveEmptyHierarchyNames");
		StringBuilder stringBuilder = new StringBuilder(string.Empty);
		foreach (DataModelingPerspective perspective in _sandbox.Perspectives)
		{
			Dictionary<string, IEnumerable<DataModelingHierarchy>> tableEmptyHierarchiesMappings = GetTableEmptyHierarchiesMappings(perspective);
			StringBuilder stringBuilder2 = new StringBuilder(string.Empty);
			foreach (string key in tableEmptyHierarchiesMappings.Keys)
			{
				StringBuilder stringBuilder3 = new StringBuilder();
				foreach (DataModelingHierarchy item in tableEmptyHierarchiesMappings[key])
				{
					stringBuilder3.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}", item.Name, ',');
				}
				if (stringBuilder3.Length != 0)
				{
					stringBuilder3.Remove(stringBuilder3.Length - 1, 1);
					string value = string.Format(CultureInfo.InvariantCulture, "<{0} {1}=\"{2}\" {3}=\"{4}\"/>", "Table", "Name", key, "EmptyHierarchyNames", stringBuilder3.ToString());
					stringBuilder2.Append(value);
				}
			}
			if (stringBuilder2.Length != 0)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "<{0}>{1}</{0}>", "Tables", stringBuilder2.ToString());
				string value2 = string.Format(CultureInfo.InvariantCulture, "<{0} {1}=\"{2}\">{3}</{0}>", "Perspective", "Name", perspective.Name, text);
				stringBuilder.Append(value2);
			}
		}
		if (stringBuilder.Length != 0)
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "<?xml version=\"1.0\" encoding=\"UTF-16\"?><Perspectives>{0}</Perspectives>", stringBuilder.ToString());
			((ModelComponent)dataModelingSandboxAmo.Cube).Annotations.Add("PerspectiveEmptyHierarchyNames", text2);
		}
	}

	private void WriteMeasureReference(IDataModelingObjectReference<DataModelingMeasure> measureRef, Perspective p)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		DataModelingMeasure dataModelingMeasure = measureRef.Resolve(_sandbox);
		string iD = ((NamedComponent)((DataModelingTableAmo)_sandbox.Tables[dataModelingMeasure.Table]).MeasureGroup).ID;
		if (!p.MeasureGroups.Contains(iD))
		{
			PerspectiveMeasureGroup val = new PerspectiveMeasureGroup();
			val.MeasureGroupID = iD;
			p.MeasureGroups.Add(val);
		}
		PerspectiveCalculation val2 = new PerspectiveCalculation();
		val2.Name = string.Format(CultureInfo.InvariantCulture, "[Measures].[{0}]", dataModelingMeasure.Name);
		val2.Type = (PerspectiveCalculationType)0;
		p.Calculations.Add(val2);
		if (dataModelingMeasure is DataModelingKpi)
		{
			PerspectiveKpi val3 = new PerspectiveKpi(dataModelingMeasure.Name);
			p.Kpis.Add(val3);
		}
	}

	private void WriteNonEmptyHierarchyReference(IDataModelingObjectReference<DataModelingHierarchy> hierarchyRef, Perspective p)
	{
		DataModelingHierarchy dataModelingHierarchy = hierarchyRef.Resolve(_sandbox);
		if (!dataModelingHierarchy.Levels.Any())
		{
			DataModelingTableAmo dataModelingTableAmo = (DataModelingTableAmo)_sandbox.Tables[dataModelingHierarchy.TableName];
			string iD = ((NamedComponent)dataModelingTableAmo.Dimension).ID;
			PerspectiveDimension val = (p.Dimensions.Contains(iD) ? p.Dimensions[iD] : p.Dimensions.Add(iD));
			val.Hierarchies.Add(dataModelingHierarchy.ID);
		}
	}

	private void WriteReference(IDataModelingObjectReference reference, Perspective p)
	{
		if (reference.IsValid(_sandbox))
		{
			if (reference is IDataModelingObjectReference<DataModelingMeasure> measureRef)
			{
				WriteMeasureReference(measureRef, p);
			}
			else if (reference is IDataModelingObjectReference<DataModelingColumn> columnRef)
			{
				WriteColumnReference(columnRef, p);
			}
			else if (reference is IDataModelingObjectReference<DataModelingHierarchy> hierarchyRef)
			{
				WriteNonEmptyHierarchyReference(hierarchyRef, p);
			}
		}
	}
}
