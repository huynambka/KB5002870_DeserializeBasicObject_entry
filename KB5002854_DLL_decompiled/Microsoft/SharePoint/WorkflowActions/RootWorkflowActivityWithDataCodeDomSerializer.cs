using System.CodeDom;
using System.Collections;
using System.ComponentModel.Design.Serialization;
using System.Workflow.ComponentModel.Serialization;

namespace Microsoft.SharePoint.WorkflowActions;

public class RootWorkflowActivityWithDataCodeDomSerializer : ActivityTypeCodeDomSerializer
{
	public override CodeTypeDeclaration Serialize(IDesignerSerializationManager manager, object obj, ICollection members)
	{
		CodeTypeDeclaration codeTypeDeclaration = base.Serialize(manager, obj, members);
		if (obj is RootWorkflowActivityWithData rootWorkflowActivityWithData)
		{
			foreach (WorkflowDataField workflowField in rootWorkflowActivityWithData.WorkflowFields)
			{
				CodeMemberField codeMemberField = new CodeMemberField(workflowField.Type, workflowField.Name);
				codeMemberField.Attributes = (MemberAttributes)24578;
				codeTypeDeclaration.Members.Add(codeMemberField);
			}
		}
		return codeTypeDeclaration;
	}

	public override object Deserialize(IDesignerSerializationManager manager, CodeTypeDeclaration declaration)
	{
		object obj = base.Deserialize(manager, declaration);
		if (obj is RootWorkflowActivityWithData rootWorkflowActivityWithData)
		{
			foreach (CodeTypeMember member in declaration.Members)
			{
				if (member is CodeMemberField)
				{
					CodeMemberField codeMemberField = member as CodeMemberField;
					WorkflowDataField item = new WorkflowDataField(codeMemberField.Name, codeMemberField.Type.BaseType);
					rootWorkflowActivityWithData.WorkflowFields.Add(item);
				}
			}
		}
		return obj;
	}
}
