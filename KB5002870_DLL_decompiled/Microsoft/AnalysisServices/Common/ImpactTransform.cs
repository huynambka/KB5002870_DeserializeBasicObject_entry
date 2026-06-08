using System;

namespace Microsoft.AnalysisServices.Common;

public class ImpactTransform<T> : ImpactRuleBase where T : class
{
	public Func<T, ObjectPath, ObjectPathImpactItem> ImpactTransformation { get; private set; }

	public Func<T, ObjectPath, ObjectPath, ObjectPathImpactItem> MoveImpactTransformation { get; private set; }

	private ImpactTransform(ImpactType impactType, string[] pathMatch, string[] newPathMatch, bool useMatchStart)
		: base(impactType, pathMatch, newPathMatch, useMatchStart)
	{
	}

	public bool TryApply(ObjectPathImpactItem change, out Func<T, ObjectPathImpactItem> appliedTransformation)
	{
		appliedTransformation = null;
		if (change.Type == base.ImpactType)
		{
			string[] matchedElements2;
			string[] matchedElements;
			switch (base.ImpactType)
			{
			case ImpactType.Created:
				if ((base.UseMatchStart && change.Path.MatchStart(base.NewPathMatch, out matchedElements2)) || (!base.UseMatchStart && change.Path.Match(base.NewPathMatch, out matchedElements2)))
				{
					appliedTransformation = (T typedObject) => ImpactTransformation(typedObject, change.Path);
					return true;
				}
				break;
			case ImpactType.Deleted:
				if ((base.UseMatchStart && change.PreviousPath.MatchStart(base.PathMatch, out matchedElements)) || (!base.UseMatchStart && change.PreviousPath.Match(base.PathMatch, out matchedElements)))
				{
					appliedTransformation = (T typedObject) => ImpactTransformation(typedObject, change.PreviousPath);
					return true;
				}
				break;
			case ImpactType.Moved:
				if ((base.UseMatchStart && change.PreviousPath.MatchStart(base.PathMatch, out matchedElements) && change.Path.MatchStart(base.NewPathMatch, out matchedElements2)) || (!base.UseMatchStart && change.PreviousPath.Match(base.PathMatch, out matchedElements) && change.Path.Match(base.NewPathMatch, out matchedElements2)))
				{
					appliedTransformation = (T typedObject) => MoveImpactTransformation(typedObject, change.PreviousPath, change.Path);
					return true;
				}
				break;
			case ImpactType.Updated:
				if ((base.UseMatchStart && change.PreviousPath.MatchStart(base.PathMatch, out matchedElements)) || (!base.UseMatchStart && change.PreviousPath.Match(base.PathMatch, out matchedElements)))
				{
					appliedTransformation = (T typedObject) => ImpactTransformation(typedObject, change.PreviousPath);
					return true;
				}
				break;
			}
		}
		return false;
	}

	public static ImpactTransform<T> TransformUnknownImpact(Func<T, ObjectPath, ObjectPathImpactItem> action)
	{
		return TransformUpdated(new string[0], action, useMatchStart: false);
	}

	public static ImpactTransform<T> TransformUpdatedStartWith(string[] path, Func<T, ObjectPath, ObjectPathImpactItem> action)
	{
		return TransformUpdated(path, action, useMatchStart: true);
	}

	private static ImpactTransform<T> TransformUpdated(string[] path, Func<T, ObjectPath, ObjectPathImpactItem> transformation, bool useMatchStart)
	{
		ImpactTransform<T> impactTransform = new ImpactTransform<T>(ImpactType.Updated, path, null, useMatchStart);
		impactTransform.ImpactTransformation = transformation;
		return impactTransform;
	}

	public static ImpactTransform<T> TransformDeleted(string[] path, Func<T, ObjectPath, ObjectPathImpactItem> transformation)
	{
		return TransformDeleted(path, transformation, useMatchStart: false);
	}

	public static ImpactTransform<T> TransformDeletedStartWith(string[] path, Func<T, ObjectPath, ObjectPathImpactItem> transformation)
	{
		return TransformDeleted(path, transformation, useMatchStart: true);
	}

	private static ImpactTransform<T> TransformDeleted(string[] path, Func<T, ObjectPath, ObjectPathImpactItem> transformation, bool useMatchStart)
	{
		ImpactTransform<T> impactTransform = new ImpactTransform<T>(ImpactType.Deleted, path, null, useMatchStart);
		impactTransform.ImpactTransformation = transformation;
		return impactTransform;
	}

	public static ImpactTransform<T> TransformCreated(string[] path, Func<T, ObjectPath, ObjectPathImpactItem> transformation)
	{
		return TransformCreated(path, transformation, useMatchStart: false);
	}

	public static ImpactTransform<T> TransformCreatedStartWith(string[] path, Func<T, ObjectPath, ObjectPathImpactItem> transformation)
	{
		return TransformCreated(path, transformation, useMatchStart: true);
	}

	private static ImpactTransform<T> TransformCreated(string[] path, Func<T, ObjectPath, ObjectPathImpactItem> transformation, bool useMatchStart)
	{
		ImpactTransform<T> impactTransform = new ImpactTransform<T>(ImpactType.Created, null, path, useMatchStart);
		impactTransform.ImpactTransformation = transformation;
		return impactTransform;
	}

	public static ImpactTransform<T> TransformMoved(string[] oldPath, string[] newPath, Func<T, ObjectPath, ObjectPath, ObjectPathImpactItem> transformation)
	{
		return TransformMoved(oldPath, newPath, transformation, useMatchStart: false);
	}

	public static ImpactTransform<T> TransformMovedStartWith(string[] oldPath, string[] newPath, Func<T, ObjectPath, ObjectPath, ObjectPathImpactItem> transformation)
	{
		return TransformMoved(oldPath, newPath, transformation, useMatchStart: true);
	}

	private static ImpactTransform<T> TransformMoved(string[] oldPath, string[] newPath, Func<T, ObjectPath, ObjectPath, ObjectPathImpactItem> transformation, bool useMatchStart)
	{
		ImpactTransform<T> impactTransform = new ImpactTransform<T>(ImpactType.Moved, oldPath, newPath, useMatchStart);
		impactTransform.MoveImpactTransformation = transformation;
		return impactTransform;
	}
}
