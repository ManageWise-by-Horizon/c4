using Structurizr;
using System.Linq;

namespace c4_model_design
{
    public class ScrumArtifactsComponentsDiagram
    {
        private readonly C4 c4;

        // Controllers para artefactos principales
        public Component ProductBacklogController { get; private set; }
        public Component SprintBacklogController { get; private set; }
        public Component IncrementController { get; private set; }
        public Component DefinitionOfDoneController { get; private set; }

        // Controllers para ceremonias Scrum
        public Component SprintController { get; private set; }
        public Component SprintPlanningController { get; private set; }
        public Component DailyStandupController { get; private set; }
        public Component SprintReviewController { get; private set; }
        public Component RetrospectiveController { get; private set; }

        // Services especializados en Scrum
        public Component ProductBacklogService { get; private set; }
        public Component SprintBacklogService { get; private set; }
        public Component IncrementService { get; private set; }
        public Component DefinitionOfDoneService { get; private set; }

        // Services para métricas y análisis Scrum
        public Component BurndownService { get; private set; }
        public Component VelocityService { get; private set; }
        public Component SprintMetricsService { get; private set; }
        public Component TeamPerformanceService { get; private set; }

        // Services para ceremonias
        public Component SprintPlanningService { get; private set; }
        public Component DailyStandupService { get; private set; }
        public Component SprintReviewService { get; private set; }
        public Component RetrospectiveService { get; private set; }

        // Services de soporte
        public Component ImpedimentService { get; private set; }
        public Component ScrumEventsService { get; private set; }
        public Component ScrumMetricsService { get; private set; }

        // Repositories especializados
        public Component ProductBacklogRepository { get; private set; }
        public Component SprintBacklogRepository { get; private set; }
        public Component SprintRepository { get; private set; }
        public Component IncrementRepository { get; private set; }
        public Component RetrospectiveRepository { get; private set; }
        public Component MetricsRepository { get; private set; }
        public Component ImpedimentRepository { get; private set; }
        public Component CeremoniesRepository { get; private set; }

        public ScrumArtifactsComponentsDiagram(C4 c4)
        {
            this.c4 = c4;
        }

        public void Generate()
        {
            AddElements();
            AddRelationships();
            ApplyStyles();
            CreateView();
        }

        private void AddElements()
        {
            // FIXED: Changed to "ManageWise"
            var managewise = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var scrumArtifactsService = managewise.Containers.First(c => c.Name == "Scrum Artifacts Service");

            // Controllers para artefactos principales
            ProductBacklogController = scrumArtifactsService.AddComponent(
                "Product Backlog Controller",
                "Gestión del Product Backlog y priorización",
                "Spring Boot Controller"
            );

            SprintBacklogController = scrumArtifactsService.AddComponent(
                "Sprint Backlog Controller",
                "Gestión del Sprint Backlog y compromisos",
                "Spring Boot Controller"
            );

            IncrementController = scrumArtifactsService.AddComponent(
                "Increment Controller",
                "Gestión de incrementos de producto",
                "Spring Boot Controller"
            );

            DefinitionOfDoneController = scrumArtifactsService.AddComponent(
                "Definition of Done Controller",
                "Gestión de criterios de aceptación y DoD",
                "Spring Boot Controller"
            );

            // Controllers para ceremonias Scrum
            SprintController = scrumArtifactsService.AddComponent(
                "Sprint Controller",
                "Gestión completa del ciclo de vida de sprints",
                "Spring Boot Controller"
            );

            SprintPlanningController = scrumArtifactsService.AddComponent(
                "Sprint Planning Controller",
                "Gestión de ceremonias de planning",
                "Spring Boot Controller"
            );

            DailyStandupController = scrumArtifactsService.AddComponent(
                "Daily Standup Controller",
                "Gestión de daily standups",
                "Spring Boot Controller"
            );

            SprintReviewController = scrumArtifactsService.AddComponent(
                "Sprint Review Controller",
                "Gestión de sprint reviews y demos",
                "Spring Boot Controller"
            );

            RetrospectiveController = scrumArtifactsService.AddComponent(
                "Retrospective Controller",
                "Gestión de retrospectivas",
                "Spring Boot Controller"
            );

            // Services especializados en Scrum
            ProductBacklogService = scrumArtifactsService.AddComponent(
                "Product Backlog Service",
                "Lógica de negocio para Product Backlog",
                "Spring Service"
            );

            SprintBacklogService = scrumArtifactsService.AddComponent(
                "Sprint Backlog Service",
                "Lógica de negocio para Sprint Backlog",
                "Spring Service"
            );

            IncrementService = scrumArtifactsService.AddComponent(
                "Increment Service",
                "Lógica de negocio para incrementos",
                "Spring Service"
            );

            DefinitionOfDoneService = scrumArtifactsService.AddComponent(
                "Definition of Done Service",
                "Lógica de negocio para DoD",
                "Spring Service"
            );

            // Services para métricas y análisis Scrum
            BurndownService = scrumArtifactsService.AddComponent(
                "Burndown Service",
                "Generación de gráficos burndown y burnup",
                "Spring Service"
            );

            VelocityService = scrumArtifactsService.AddComponent(
                "Velocity Service",
                "Cálculo de velocidad del equipo y predicciones",
                "Spring Service"
            );

            SprintMetricsService = scrumArtifactsService.AddComponent(
                "Sprint Metrics Service",
                "Métricas específicas de sprints",
                "Spring Service"
            );

            TeamPerformanceService = scrumArtifactsService.AddComponent(
                "Team Performance Service",
                "Análisis de rendimiento del equipo",
                "Spring Service"
            );

            // Services para ceremonias
            SprintPlanningService = scrumArtifactsService.AddComponent(
                "Sprint Planning Service",
                "Facilitación de planning y estimaciones",
                "Spring Service"
            );

            DailyStandupService = scrumArtifactsService.AddComponent(
                "Daily Standup Service",
                "Gestión de daily standups y impedimentos",
                "Spring Service"
            );

            SprintReviewService = scrumArtifactsService.AddComponent(
                "Sprint Review Service",
                "Gestión de sprint reviews y demos",
                "Spring Service"
            );

            RetrospectiveService = scrumArtifactsService.AddComponent(
                "Retrospective Service",
                "Gestión de retrospectivas y mejoras continuas",
                "Spring Service"
            );

            // Services de soporte
            ImpedimentService = scrumArtifactsService.AddComponent(
                "Impediment Service",
                "Tracking y resolución de impedimentos",
                "Spring Service"
            );

            ScrumEventsService = scrumArtifactsService.AddComponent(
                "Scrum Events Service",
                "Coordinación de eventos y ceremonias Scrum",
                "Spring Service"
            );

            ScrumMetricsService = scrumArtifactsService.AddComponent(
                "Scrum Metrics Service",
                "Métricas avanzadas de metodología Scrum",
                "Spring Service"
            );

            // Repositories especializados
            ProductBacklogRepository = scrumArtifactsService.AddComponent(
                "Product Backlog Repository",
                "Acceso a datos del Product Backlog en BD centralizada",
                "Spring Data JPA"
            );

            SprintBacklogRepository = scrumArtifactsService.AddComponent(
                "Sprint Backlog Repository",
                "Acceso a datos del Sprint Backlog en BD centralizada",
                "Spring Data JPA"
            );

            SprintRepository = scrumArtifactsService.AddComponent(
                "Sprint Repository",
                "Acceso a datos de sprints en BD centralizada",
                "Spring Data JPA"
            );

            IncrementRepository = scrumArtifactsService.AddComponent(
                "Increment Repository",
                "Acceso a datos de incrementos en BD centralizada",
                "Spring Data JPA"
            );

            RetrospectiveRepository = scrumArtifactsService.AddComponent(
                "Retrospective Repository",
                "Acceso a datos de retrospectivas en BD centralizada",
                "Spring Data JPA"
            );

            MetricsRepository = scrumArtifactsService.AddComponent(
                "Metrics Repository",
                "Acceso a datos de métricas Scrum en BD centralizada",
                "Spring Data JPA"
            );

            ImpedimentRepository = scrumArtifactsService.AddComponent(
                "Impediment Repository",
                "Acceso a datos de impedimentos en BD centralizada",
                "Spring Data JPA"
            );

            CeremoniesRepository = scrumArtifactsService.AddComponent(
                "Ceremonies Repository",
                "Acceso a datos de ceremonias Scrum en BD centralizada",
                "Spring Data JPA"
            );
        }

        private void AddRelationships()
        {
            // FIXED: Changed to "ManageWise"
            var managewise = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var centralDatabase = managewise.Containers.First(c => c.Name == "Centralized Database");
            var apiGateway = managewise.Containers.First(c => c.Name == "API Gateway");
            var projectService = managewise.Containers.First(c => c.Name == "Project Management Service");
            var aiService = managewise.Containers.First(c => c.Name == "AI Integration Service");
            var notificationService = managewise.Containers.First(c => c.Name == "Notification Service");
            var googleMeet = c4.Model.SoftwareSystems.First(s => s.Name == "Google Meet");

            // Relaciones Controllers -> Services
            ProductBacklogController.Uses(ProductBacklogService, "Gestiona Product Backlog");
            SprintBacklogController.Uses(SprintBacklogService, "Gestiona Sprint Backlog");
            IncrementController.Uses(IncrementService, "Gestiona incrementos");
            DefinitionOfDoneController.Uses(DefinitionOfDoneService, "Gestiona DoD");
            
            SprintController.Uses(SprintBacklogService, "Gestiona sprints");
            SprintPlanningController.Uses(SprintPlanningService, "Facilita planning");
            DailyStandupController.Uses(DailyStandupService, "Gestiona daily standups");
            SprintReviewController.Uses(SprintReviewService, "Gestiona sprint reviews");
            RetrospectiveController.Uses(RetrospectiveService, "Gestiona retrospectivas");

            // Relaciones Services -> Repositories
            ProductBacklogService.Uses(ProductBacklogRepository, "Acceso a Product Backlog");
            SprintBacklogService.Uses(SprintBacklogRepository, "Acceso a Sprint Backlog");
            IncrementService.Uses(IncrementRepository, "Acceso a incrementos");
            DefinitionOfDoneService.Uses(ProductBacklogRepository, "Acceso a criterios DoD");
            
            BurndownService.Uses(SprintRepository, "Genera burndown charts");
            BurndownService.Uses(MetricsRepository, "Almacena métricas burndown");
            VelocityService.Uses(SprintRepository, "Calcula velocidad");
            VelocityService.Uses(MetricsRepository, "Almacena velocidad histórica");
            SprintMetricsService.Uses(MetricsRepository, "Métricas de sprint");
            TeamPerformanceService.Uses(MetricsRepository, "Métricas de equipo");
            
            SprintPlanningService.Uses(SprintRepository, "Facilita planning");
            SprintPlanningService.Uses(ProductBacklogRepository, "Selecciona items");
            DailyStandupService.Uses(SprintRepository, "Tracking daily progress");
            DailyStandupService.Uses(ImpedimentService, "Registra impedimentos");
            SprintReviewService.Uses(IncrementRepository, "Presenta incrementos");
            RetrospectiveService.Uses(RetrospectiveRepository, "Gestiona retrospectivas");
            
            ImpedimentService.Uses(ImpedimentRepository, "Tracking impedimentos");
            ScrumEventsService.Uses(CeremoniesRepository, "Coordina ceremonias");
            ScrumMetricsService.Uses(MetricsRepository, "Métricas Scrum avanzadas");

            // Relaciones entre Services
            ProductBacklogService.Uses(SprintPlanningService, "Prepara items para planning");
            SprintBacklogService.Uses(DailyStandupService, "Proporciona contexto para standups");
            IncrementService.Uses(SprintReviewService, "Prepara incrementos para demo");
            ImpedimentService.Uses(ScrumEventsService, "Notifica impedimentos críticos");

            // Relación con la base de datos
            ProductBacklogRepository.Uses(centralDatabase, "Persiste datos de Product Backlog", "JDBC");
            SprintBacklogRepository.Uses(centralDatabase, "Persiste datos de Sprint Backlog", "JDBC");
            SprintRepository.Uses(centralDatabase, "Persiste datos de sprints", "JDBC");
            IncrementRepository.Uses(centralDatabase, "Persiste datos de incrementos", "JDBC");
            RetrospectiveRepository.Uses(centralDatabase, "Persiste datos de retrospectivas", "JDBC");
            MetricsRepository.Uses(centralDatabase, "Persiste métricas Scrum", "JDBC");
            ImpedimentRepository.Uses(centralDatabase, "Persiste datos de impedimentos", "JDBC");
            CeremoniesRepository.Uses(centralDatabase, "Persiste datos de ceremonias", "JDBC");

            // Relación con el API Gateway
            apiGateway.Uses(ProductBacklogController, "Gestión de Product Backlog", "HTTP/REST");
            apiGateway.Uses(SprintBacklogController, "Gestión de Sprint Backlog", "HTTP/REST");
            apiGateway.Uses(IncrementController, "Gestión de incrementos", "HTTP/REST");
            apiGateway.Uses(DefinitionOfDoneController, "Gestión de DoD", "HTTP/REST");
            apiGateway.Uses(SprintController, "Gestión de sprints", "HTTP/REST");
            apiGateway.Uses(SprintPlanningController, "Gestión de planning", "HTTP/REST");
            apiGateway.Uses(DailyStandupController, "Gestión de standups", "HTTP/REST");
            apiGateway.Uses(SprintReviewController, "Gestión de reviews", "HTTP/REST");
            apiGateway.Uses(RetrospectiveController, "Gestión de retrospectivas", "HTTP/REST");

            // Relaciones con otros servicios
            ProductBacklogController.Uses(aiService, "Solicita generación de contenido Scrum", "HTTP/REST");
            SprintPlanningController.Uses(aiService, "Solicita asistencia en estimaciones", "HTTP/REST");
            RetrospectiveController.Uses(aiService, "Solicita análisis de retrospectivas", "HTTP/REST");
            
            SprintController.Uses(notificationService, "Notifica eventos de ceremonias", "HTTP/REST");
            DailyStandupController.Uses(notificationService, "Notifica recordatorios de standup", "HTTP/REST");
            
            SprintController.Uses(projectService, "Obtiene información de proyectos", "HTTP/REST");
            ProductBacklogController.Uses(projectService, "Consulta backlog del proyecto", "HTTP/REST");

            // Relación con sistema externo
            SprintPlanningController.Uses(googleMeet, "Crea reuniones de planning", "Google Meet API");
            DailyStandupController.Uses(googleMeet, "Crea reuniones de daily", "Google Meet API");
            SprintReviewController.Uses(googleMeet, "Crea reuniones de review", "Google Meet API");
            RetrospectiveController.Uses(googleMeet, "Crea reuniones de retrospective", "Google Meet API");
        }

        private void ApplyStyles()
        {
            Styles styles = c4.ViewSet.Configuration.Styles;

            // REMOVED DUPLICATE STYLES - These are already defined in IAMComponents.cs:
            // - Tags.Component
            // - "Spring Boot Controller" 
            // - "Spring Service"
            // - "Spring Data JPA"

            // Keep only unique styles for Scrum-specific components
            styles.Add(new ElementStyle("Product Backlog") { 
                Background = "#3949ab", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("Sprint Backlog") { 
                Background = "#43a047", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("Increment") { 
                Background = "#8e24aa", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("Ceremonies") { 
                Background = "#e53935", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("Metrics") { 
                Background = "#fb8c00", 
                Color = "#000000",
                Shape = Shape.Component 
            });
        }

        private void CreateView()
        {
            // FIXED: Changed to "ManageWise"
            var managewise = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var scrumArtifactsService = managewise.Containers.First(c => c.Name == "Scrum Artifacts Service");
            
            var componentView = c4.ViewSet.CreateComponentView(
                scrumArtifactsService,
                "ScrumArtifactsComponents",
                "Componentes del servicio especializado de Scrum Artifacts"
            );

            // Agregar todos los componentes del Scrum Artifacts Service
            componentView.AddAllComponents();
            
            // Agregar elementos externos relacionados
            var centralDatabase = managewise.Containers.First(c => c.Name == "Centralized Database");
            var apiGateway = managewise.Containers.First(c => c.Name == "API Gateway");
            var projectService = managewise.Containers.First(c => c.Name == "Project Management Service");
            var aiService = managewise.Containers.First(c => c.Name == "AI Integration Service");
            var notificationService = managewise.Containers.First(c => c.Name == "Notification Service");
            var googleMeet = c4.Model.SoftwareSystems.First(s => s.Name == "Google Meet");
            
            componentView.Add(centralDatabase);
            componentView.Add(apiGateway);
            componentView.Add(projectService);
            componentView.Add(aiService);
            componentView.Add(notificationService);
            componentView.Add(googleMeet);
        }
    }
}