using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.RichFields;
using Microsoft.Ceres.NlpBase.RichTypes;

namespace Microsoft.Ceres.ContentEngine.NlpOperators;

public static class TextualFields
{
	public static IEnumerable<IRecord> Where(this IAnnotationStoreReader reader, IUpdateableRecord resultHolder, Func<IAnnotation, bool> predicate, AnnotationDetail detailLevel, object source, SortOrder order)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return Extracts.ToRecords(resultHolder, reader.Query(predicate, order, true), detailLevel, source);
	}

	public static IEnumerable<IRecord> Where(this IAnnotationStoreReader reader, IUpdateableRecord resultHolder, Func<IAnnotation, bool> predicate, long startingpoint, long endpoint, AnnotationDetail detailLevel, object source, SortOrder order)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		return Extracts.ToRecords(resultHolder, reader.Query(predicate, startingpoint, endpoint, order), detailLevel, source);
	}

	public static IEnumerable<IRecord> Where(this IAnnotationStoreReader reader, IUpdateableRecord resultHolder, Expression<Func<IAnnotation, bool>> predicate, AnnotationDetail detailLevel, object source, SortOrder order)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return reader.Where(resultHolder, predicate.Compile(), detailLevel, source, order);
	}

	public static IEnumerable<IRecord> Where(this IAnnotationStoreReader store, IUpdateableRecord resultHolder, Expression<Func<IAnnotation, bool>> predicate, AnnotationDetail detailLevel, object source)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		return store.Where(resultHolder, predicate, detailLevel, source, (SortOrder)0);
	}

	public static IEnumerable<IRecord> Where(this IAnnotationStoreReader store, IUpdateableRecord resultHolder, Func<IAnnotation, bool> predicate, AnnotationDetail detailLevel, object source)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		return store.Where(resultHolder, predicate, detailLevel, source, (SortOrder)0);
	}

	public static IEnumerable<IRecord> Where(this IAnnotationStoreReader store, IUpdateableRecord resultHolder, Func<IAnnotation, bool> predicate, long startingpoint, long endpoint, AnnotationDetail detailLevel, object source)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return store.Where(resultHolder, predicate, startingpoint, endpoint, detailLevel, source, (SortOrder)0);
	}

	public static void PutAnnotationProducer(this IAnnotationStoreReadWriter readWriter, IEnumerator<IRecord> matches, char delimiter1, char delimiter2, TextualType typeDescriptor, bool consume)
	{
		readWriter.PutAnnotationProducer(Extracts.ToAnnotationCommands(readWriter, matches, (AnnotationDetail)2, delimiter1, delimiter2, typeDescriptor), consume);
	}
}
