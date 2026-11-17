using QuestPDF.Infrastructure;

namespace Api.Infrastructure.Documents
{
    public class UserDocument : IDocument
    {
        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            throw new NotImplementedException();
        }
    }
}