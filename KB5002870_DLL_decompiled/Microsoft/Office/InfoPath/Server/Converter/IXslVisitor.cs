namespace Microsoft.Office.InfoPath.Server.Converter;

internal interface IXslVisitor
{
	void VisitStyleSheet(XslStyleSheet stylesheet);

	void VisitTemplate(XslTemplate template);

	void VisitInstruction(XslInstruction instruction);

	void VisitNamespaceAlias(XslNamespaceAlias namespaceAlias);

	void VisitValueOf(XslValueOf valueOf);

	void VisitImport(XslImport import);

	void VisitInclude(XslInclude include);

	void VisitStripSpace(XslStripSpace stripSpace);

	void VisitPreserveSpace(XslPreserveSpace preserveSpace);

	void VisitOutput(XslOutput output);

	void VisitKey(XslKey key);

	void VisitDecimalFormat(XslDecimalFormat decimalFormat);

	void VisitCopyOf(XslCopyOf copyOf);

	void VisitNumber(XslNumber number);

	void VisitApplyTemplates(XslApplyTemplates applyTemplates);

	void VisitApplyImports(XslApplyImports applyImports);

	void VisitForEach(XslForEach forEach);

	void VisitSort(XslSort sort);

	void VisitIf(XslIf ifElement);

	void VisitChoose(XslChoose choose);

	void VisitWhen(XslWhen when);

	void VisitOtherwise(XslOtherwise otherwise);

	void VisitAttributeSet(XslAttributeSet attributeSet);

	void VisitCallTemplate(XslCallTemplate callTemplate);

	void VisitWithParam(XslWithParam withParam);

	void VisitVariable(XslVariable variable);

	void VisitParam(XslParam param);

	void VisitText(XslText text);

	void VisitProcessingInstruction(XslProcessingInstruction processingInstruction);

	void VisitElement(XslElement element);

	void VisitAttributes(XslAttributes attributes);

	void VisitAttribute(XslAttribute attribute);

	void VisitComment(XslComment comment);

	void VisitCopy(XslCopy copy);

	void VisitMessage(XslMessage message);

	void VisitFallBack(XslFallBack fallBack);
}
