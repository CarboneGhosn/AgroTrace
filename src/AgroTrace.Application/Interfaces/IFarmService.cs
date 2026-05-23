using AgroTrace.Application.DTOs;

namespace AgroTrace.Application.Interfaces;

public interface IFarmService
{
    List<FarmResponseDto> GetAll();
    FarmResponseDto? GetById(Guid id);
    FarmResponseDto Create(CreateFarmDto dto);
    bool Delete(Guid id);
}