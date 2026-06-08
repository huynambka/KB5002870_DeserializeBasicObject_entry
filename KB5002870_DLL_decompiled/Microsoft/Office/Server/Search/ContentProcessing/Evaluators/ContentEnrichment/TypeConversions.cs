using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Office.Server.Search.ContentProcessingEnrichment.PropertyTypes;

namespace Microsoft.Office.Server.Search.ContentProcessing.Evaluators.ContentEnrichment;

internal static class TypeConversions
{
	private static readonly Dictionary<Type, ITypeDescriptor> PrivateTypeRegistryEvaluation;

	private static readonly Dictionary<ITypeDescriptor, Type> PrivateTypeRegistryProperty;

	private static readonly Dictionary<Type, Type> PrivateTypeRegistryPropertyValue;

	static TypeConversions()
	{
		int capacity = AbstractProperty.KnownTypes().Count();
		PrivateTypeRegistryEvaluation = new Dictionary<Type, ITypeDescriptor>(capacity);
		PrivateTypeRegistryProperty = new Dictionary<ITypeDescriptor, Type>(capacity);
		PrivateTypeRegistryPropertyValue = new Dictionary<Type, Type>(capacity);
		foreach (Type item in AbstractProperty.KnownTypes())
		{
			Type type = item.GetGenericArguments()[0];
			TypeOccurrence type2 = TypeRegistry.Singleton.GetType(type);
			PrivateTypeRegistryEvaluation[item] = type2.Type;
			PrivateTypeRegistryProperty[type2.Type] = item;
			PrivateTypeRegistryPropertyValue[item] = type;
		}
	}

	internal static bool IsCompatible(ITypeDescriptor typeDescriptor, AbstractProperty property)
	{
		return ((object)PrivateTypeRegistryEvaluation[((object)property).GetType()]).Equals((object)typeDescriptor);
	}

	private static IUpdateableField GetEvaluationField(AbstractProperty property)
	{
		ITypeDescriptor val = PrivateTypeRegistryEvaluation[((object)property).GetType()];
		IFieldImplDescriptor val2 = FieldImplRegistry.Singleton.StandardImplementation(val);
		if (val2 != null)
		{
			return val2.CreateField();
		}
		return null;
	}

	internal static ITypeDescriptor GetEvaluationType(AbstractProperty property)
	{
		return PrivateTypeRegistryEvaluation[((object)property).GetType()];
	}

	internal static Type GetPropertyType(ITypeDescriptor descriptor)
	{
		return PrivateTypeRegistryProperty[descriptor];
	}

	internal static Tuple<ITypeDescriptor, IField> PropertyToField(AbstractProperty property)
	{
		IUpdateableField evaluationField = GetEvaluationField(property);
		if (evaluationField != null)
		{
			evaluationField.Value = property.ObjectValue;
			return new Tuple<ITypeDescriptor, IField>(GetEvaluationType(property), (IField)(object)evaluationField);
		}
		return null;
	}

	internal static AbstractProperty FieldToProperty(ITypeDescriptor typeDescriptor, IField field, string name)
	{
		if ((object)typeDescriptor == (AbstractTypeDescriptor)(object)TextualType.Singleton)
		{
			ITextualField val = (ITextualField)(object)((field is ITextualField) ? field : null);
			if (val != null)
			{
				string value = ((object)val).ToString();
				Property<string> val2 = new Property<string>();
				((AbstractProperty)val2).Name = name;
				val2.Value = value;
				return (AbstractProperty)(object)val2;
			}
			return null;
		}
		if (!PrivateTypeRegistryProperty.ContainsKey(typeDescriptor))
		{
			return null;
		}
		Type type = PrivateTypeRegistryProperty[typeDescriptor];
		object obj = Activator.CreateInstance(type);
		AbstractProperty val3 = (AbstractProperty)((obj is AbstractProperty) ? obj : null);
		if (val3 != null)
		{
			val3.Name = name;
			object objectValue = field.Value;
			if (typeDescriptor.IsGenericType())
			{
				Type type2 = PrivateTypeRegistryPropertyValue[((object)val3).GetType()];
				objectValue = Activator.CreateInstance(type2, (IEnumerable)field.Value);
			}
			val3.ObjectValue = objectValue;
			return val3;
		}
		return null;
	}
}
