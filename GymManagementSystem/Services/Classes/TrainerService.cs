using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Trainers;

namespace GymManagementSystem.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IGenaricRepository<Session> _sessionRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository, IGenaricRepository<Session> sessionRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _sessionRepository = sessionRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
            => _mapper.Map<IEnumerable<TrainerViewModel>>(await _trainerRepository.GetALLAsync(ct));

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOtDefaultAsync(t => t.Id == id, ct: ct);
            if (trainer is null) return null;
            var model = _mapper.Map<TrainerDetailsViewModel>(trainer);
            model.SessionsCount = await _sessionRepository.CountAsync(s => s.TrainerId == id, ct);
            return model;
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            if (model.DateOfBirth > today.AddYears(-18) || model.HireDate.Date > DateTime.Today) return false;
            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email, ct) || await _trainerRepository.AnyAsync(t => t.Phone == model.Phone, ct)) return false;
            var trainer = _mapper.Map<Trainer>(model);
            return await _trainerRepository.AddAsync(trainer, ct) > 0;
        }

        public async Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOtDefaultAsync(t => t.Id == id, ct: ct);
            return trainer is null ? null : _mapper.Map<UpdateTrainerViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOtDefaultAsync(t => t.Id == id, tracking: true, ct: ct);
            if (trainer is null) return false;
            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email && t.Id != id, ct) || await _trainerRepository.AnyAsync(t => t.Phone == model.Phone && t.Id != id, ct)) return false;
            _mapper.Map(model, trainer);
            trainer.UpdatedAt = DateTime.Now;
            return await _trainerRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> RemoveTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOtDefaultAsync(t => t.Id == id, tracking: true, ct: ct);
            if (trainer is null || await _sessionRepository.AnyAsync(s => s.TrainerId == id, ct)) return false;
            return await _trainerRepository.DeleteAsync(trainer, ct) > 0;
        }
    }
}
