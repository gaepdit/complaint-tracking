using Cts.Domain.Entities.Complaints;

namespace EfRepositoryTests.Complaints;

public class GetNextId
{
    private IComplaintRepository _repository;

    [SetUp]
    public async Task SetUp() =>
        _repository = (await RepositoryHelper.CreateRepositoryHelperAsync()).GetComplaintRepository();

    [TearDown]
    public void TearDown() => _repository.Dispose();

    [Test]
    public void GivenEF_ReturnsNull()
    {
        _repository.GetNextId().Should().BeNull();
    }
}
