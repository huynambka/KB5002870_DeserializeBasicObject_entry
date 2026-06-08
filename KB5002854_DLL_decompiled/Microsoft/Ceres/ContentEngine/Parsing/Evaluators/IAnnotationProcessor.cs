namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal interface IAnnotationProcessor
{
	ContentHandlerAnnotation ProcessAnnotation(ContentHandlerAnnotation annotation);
}
