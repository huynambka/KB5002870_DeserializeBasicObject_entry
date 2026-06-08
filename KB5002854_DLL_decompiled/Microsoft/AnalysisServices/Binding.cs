using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.AnalysisServices.Design.BindingDesigner, Microsoft.AnalysisServices.Design", typeof(IDesigner))]
[Guid("BBACE699-683F-4d4b-BDB1-43B824816CE5")]
[XmlInclude(typeof(AttributeBinding))]
[XmlInclude(typeof(CalculatedMeasureBinding))]
[XmlInclude(typeof(ColumnBinding))]
[XmlInclude(typeof(CubeAttributeBinding))]
[XmlInclude(typeof(CubeDimensionBinding))]
[XmlInclude(typeof(DataSourceViewBinding))]
[XmlInclude(typeof(DimensionBinding))]
[XmlInclude(typeof(ExpressionBinding))]
[XmlInclude(typeof(InheritedBinding))]
[XmlInclude(typeof(MeasureBinding))]
[XmlInclude(typeof(MeasureGroupBinding))]
[XmlInclude(typeof(MeasureGroupDimensionBinding))]
[XmlInclude(typeof(ProactiveCachingBinding))]
[XmlInclude(typeof(RowBinding))]
[XmlInclude(typeof(RowNumberBinding))]
[XmlInclude(typeof(TabularBinding))]
[XmlInclude(typeof(TimeAttributeBinding))]
[XmlInclude(typeof(TimeBinding))]
[XmlInclude(typeof(UserDefinedGroupBinding))]
public abstract class Binding : Component, ICloneable, IBinding, IComponent, IDisposable
{
	internal const string BindingToStringDelimiter = ".";

	private object parent;

	[Browsable(false)]
	[XmlIgnore]
	public object Parent
	{
		get
		{
			if (parent is BindingCollection)
			{
				return ((BindingCollection)parent).parent;
			}
			return parent;
		}
	}

	[XmlIgnore]
	internal BindingCollection OwningCollection => parent as BindingCollection;

	object ICloneable.Clone()
	{
		return Clone();
	}

	internal static Binding ChangeValue(object obj, Binding oldValue, Binding newValue)
	{
		if (oldValue != newValue)
		{
			if (newValue != null && newValue.parent != null)
			{
				throw new InvalidOperationException(SR.Binding_IsAlreadyUsedForAnotherObject);
			}
			if (oldValue != null)
			{
				if (oldValue.Container != null)
				{
					oldValue.Container.Remove(oldValue);
				}
				oldValue.parent = null;
			}
			if (newValue != null)
			{
				IContainer container = newValue.Container;
				IContainer container2 = ((!(obj is BindingCollection)) ? ((Component)obj).Container : ((Component)(object)((BindingCollection)obj).parent)?.Container);
				if (container != container2)
				{
					container?.Remove(newValue);
					container2?.Add(newValue);
				}
				newValue.parent = obj;
			}
		}
		return newValue;
	}

	public abstract Binding Clone();

	protected Binding CopyTo(Binding obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (obj == this)
		{
			throw new InvalidOperationException(SR.Copy_DestinationIsSelf);
		}
		return obj;
	}
}
