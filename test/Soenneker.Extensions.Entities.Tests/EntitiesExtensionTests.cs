using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.Entities.Tests;

public sealed class EntitiesExtensionTests : UnitTest
{
    [Test]
    public void Default()
    {

    }

    [Test]
    public async System.Threading.Tasks.Task Only_the_final_separator_splits_a_combined_id()
    {
        var entity = new Soenneker.Entities.Entity.Entity { Id = "tenant:partition:document" };
        await Assert.That(entity.ToDocumentId()).IsEqualTo("document");
        await Assert.That(entity.ToPartitionKey()).IsEqualTo("tenant:partition");
        entity.Id = "single";
        await Assert.That(entity.ToDocumentId()).IsEqualTo("single");
        await Assert.That(entity.ToPartitionKey()).IsEqualTo("single");
        entity.Id = ":";
        await Assert.That(entity.ToDocumentId()).IsEqualTo(string.Empty);
        await Assert.That(entity.ToPartitionKey()).IsEqualTo(string.Empty);
    }
}
