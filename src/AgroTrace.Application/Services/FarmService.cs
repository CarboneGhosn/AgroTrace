using AgroTrace.Application.DTOs;
using AgroTrace.Application.Interfaces;
using AgroTrace.Domain.Entities;

namespace AgroTrace.Application.Services;

public class FarmService : IFarmService
{
    private static readonly List<Farm> _farms = new();

    public List<FarmResponseDto> GetAll()
    {
        return _farms.Select(farm => new FarmResponseDto
        {
            Id = farm.Id,
            Name = farm.Name,
            Location = farm.Location,
            TotalArea = farm.TotalArea,
            IsActive = farm.IsActive,
            CreatedAt = farm.CreatedAt
        }).ToList();
    }

    public FarmResponseDto? GetById(Guid id)
    {
        var farm = _farms.FirstOrDefault(f => f.Id == id);

        if (farm is null)
            return null;

        return new FarmResponseDto
        {
            Id = farm.Id,
            Name = farm.Name,
            Location = farm.Location,
            TotalArea = farm.TotalArea,
            IsActive = farm.IsActive,
            CreatedAt = farm.CreatedAt
        };
    }

    public FarmResponseDto Create(CreateFarmDto dto)
    {
        var farm = new Farm
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Location = dto.Location,
            TotalArea = dto.TotalArea,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _farms.Add(farm);

        return new FarmResponseDto
        {
            Id = farm.Id,
            Name = farm.Name,
            Location = farm.Location,
            TotalArea = farm.TotalArea,
            IsActive = farm.IsActive,
            CreatedAt = farm.CreatedAt
        };
    }

    public bool Delete(Guid id)
    {
        var farm = _farms.FirstOrDefault(f => f.Id == id);

        if (farm is null)
            return false;

        _farms.Remove(farm);
        return true;
    }
}