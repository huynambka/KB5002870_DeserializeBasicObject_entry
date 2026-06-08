using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;

namespace Microsoft.Ceres.NlpBase.RichFields.Extract;

public interface IAnnotationRecord
{
	IUpdateableRecord Holder { get; }

	void UpdateFrom(IAnnotation annotation);

	void UpdateFrom(IRecord other);

	void UpdateFrom(IRecord other, int count);

	IUpdatableAnnotation GetAnnotation();
}
