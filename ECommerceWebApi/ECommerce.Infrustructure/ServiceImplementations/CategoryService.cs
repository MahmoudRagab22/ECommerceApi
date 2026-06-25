using AutoMapper;
using ECommerce.Application.DTOs.Category;

namespace ECommerce.Infrustructure.ServiceImplementations
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CategoryService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();

            return _mapper.Map<IEnumerable<CategoryDto>>(categories);
        }

        public async Task<CategoryDto> GetByIdAsync(Guid id)
        {
            var matchingCategory =  await _unitOfWork.Categories.GetByIdAsync(id);

            if (matchingCategory is null)
                throw new NotFoundException("Category", id);

            return _mapper.Map<CategoryDto>(matchingCategory);
        }

        public async Task<CategoryDto> AddAsync(CreateCategoryDto createCategoryDto)
        {
            Category category = _mapper.Map<Category>(createCategoryDto);

            await _unitOfWork.Categories.AddAsync(category);
            await _unitOfWork.SaveAsync();

            return _mapper.Map<CategoryDto>(category);
        }
        public async Task UpdateAsync(Guid id, UpdateCategoryDto updateCategoryDto)
        {
            var existingCategory = await _unitOfWork.Categories.GetByIdAsync(id)
                ?? throw new NotFoundException("Category", id);


            existingCategory.Name = updateCategoryDto.Name;

            _unitOfWork.Categories.Update(existingCategory);
            await _unitOfWork.SaveAsync();

        }
        public async Task DeleteAsync(Guid id)
        {
            var existingCategory = await _unitOfWork.Categories.GetByIdAsync(id);

            if (existingCategory is null)
                throw new NotFoundException("Category", id);

            // 🔥 check لو فيه products مرتبطة
            var products = await _unitOfWork.Products
                .GetAllByConditionAsync(p => p.CategoryId == id);

            if (products.Any())
                throw new BadRequestException("Category has products and cannot be deleted");

            _unitOfWork.Categories.Remove(existingCategory);

            await _unitOfWork.SaveAsync();
        }

    }
}
