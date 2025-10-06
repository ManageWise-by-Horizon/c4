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
        public Component EpicController { get; private set; }
        public Component UserStoryController { get; private set; }
        public Component TaskController { get; private set; }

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
        public Component EstimationService { get; private set; }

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
        public Component BacklogRepository { get; private set; }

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

            EpicController = scrumArtifactsService.AddComponent(
                "Epic Controller",
                "Gestión de épicas",
                "Spring Boot Controller"
            );

            UserStoryController = scrumArtifactsService.AddComponent(
                "User Story Controller",
                "Gestión de historias de usuario",
                "Spring Boot Controller"
            );

            TaskController = scrumArtifactsService.AddComponent(
                "Task Controller",
                "Gestión de tareas",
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

            EstimationService = scrumArtifactsService.AddComponent(
               "Estimation Service",
               "Gestión de story points y estimaciones",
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
                "Acceso a datos de ceremonias (planning, review, etc.)",
                "Spring Data JPA"
            );

            BacklogRepository = scrumArtifactsService.AddComponent(
                "Backlog Repository",
                "Acceso a datos de backlog (épicas, US, tareas)",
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

            // Relaciones con API Gateway
            apiGateway.Uses(ProductBacklogController, "Gestiona Product Backlog", "HTTP/REST");
            apiGateway.Uses(SprintBacklogController, "Gestiona Sprint Backlog", "HTTP/REST");
            apiGateway.Uses(IncrementController, "Gestiona incrementos", "HTTP/REST");
            apiGateway.Uses(DefinitionOfDoneController, "Gestiona DoD", "HTTP/REST");
            apiGateway.Uses(SprintController, "Gestiona Sprints", "HTTP/REST");
            apiGateway.Uses(SprintPlanningController, "Gestiona Sprint Planning", "HTTP/REST");
            apiGateway.Uses(DailyStandupController, "Gestiona Daily Standups", "HTTP/REST");
            apiGateway.Uses(SprintReviewController, "Gestiona Sprint Reviews", "HTTP/REST");
            apiGateway.Uses(RetrospectiveController, "Gestiona Retrospectivas", "HTTP/REST");
            apiGateway.Uses(EpicController, "Gestiona Épicas", "HTTP/REST");
            apiGateway.Uses(UserStoryController, "Gestiona User Stories", "HTTP/REST");
            apiGateway.Uses(TaskController, "Gestiona Tareas", "HTTP/REST");

            // Relaciones Controllers -> Services
            ProductBacklogController.Uses(ProductBacklogService, "Ejecuta lógica de negocio");
            SprintBacklogController.Uses(SprintBacklogService, "Ejecuta lógica de negocio");
            IncrementController.Uses(IncrementService, "Ejecuta lógica de negocio");
            DefinitionOfDoneController.Uses(DefinitionOfDoneService, "Ejecuta lógica de negocio");
            SprintController.Uses(SprintBacklogService, "Gestiona ciclo de vida de sprints");
            SprintPlanningController.Uses(SprintPlanningService, "Inicia y gestiona planning");
            DailyStandupController.Uses(DailyStandupService, "Registra estado diario");
            SprintReviewController.Uses(SprintReviewService, "Gestiona demos y feedback");
            RetrospectiveController.Uses(RetrospectiveService, "Registra y analiza retrospectivas");
            EpicController.Uses(ProductBacklogService, "Gestiona épicas");
            UserStoryController.Uses(ProductBacklogService, "Gestiona user stories");
            TaskController.Uses(SprintBacklogService, "Gestiona tareas");

            // Relaciones Services -> Repositories
            ProductBacklogService.Uses(ProductBacklogRepository, "Acceso a datos de Product Backlog");
            ProductBacklogService.Uses(BacklogRepository, "Acceso a datos de Épicas, US y Tareas");
            SprintBacklogService.Uses(SprintBacklogRepository, "Acceso a datos de Sprint Backlog");
            SprintBacklogService.Uses(BacklogRepository, "Acceso a datos de Tareas");
            IncrementService.Uses(IncrementRepository, "Acceso a datos de incrementos");
            DefinitionOfDoneService.Uses(ProductBacklogRepository, "Acceso a datos de DoD");
            SprintPlanningService.Uses(SprintRepository, "Acceso a datos de Sprints");
            SprintPlanningService.Uses(ProductBacklogRepository, "Consulta Product Backlog");
            DailyStandupService.Uses(SprintBacklogRepository, "Actualiza estado de tareas");
            SprintReviewService.Uses(IncrementRepository, "Valida incrementos");
            RetrospectiveService.Uses(RetrospectiveRepository, "Acceso a datos de retrospectivas");
            BurndownService.Uses(MetricsRepository, "Acceso a datos de métricas");
            VelocityService.Uses(MetricsRepository, "Acceso a datos de métricas");
            SprintMetricsService.Uses(MetricsRepository, "Acceso a datos de métricas");
            TeamPerformanceService.Uses(MetricsRepository, "Acceso a datos de métricas");
            ImpedimentService.Uses(ImpedimentRepository, "Acceso a datos de impedimentos");
            ScrumEventsService.Uses(CeremoniesRepository, "Acceso a datos de ceremonias");
            EstimationService.Uses(BacklogRepository, "Gestiona estimaciones");

            // Relaciones entre Services
            ProductBacklogService.Uses(VelocityService, "Consulta velocidad para predicciones");
            SprintBacklogService.Uses(BurndownService, "Actualiza datos para gráfico burndown");
            SprintPlanningService.Uses(EstimationService, "Utiliza estimaciones para planning");
            DailyStandupService.Uses(ImpedimentService, "Reporta y gestiona impedimentos");
            RetrospectiveService.Uses(TeamPerformanceService, "Analiza rendimiento del equipo");
            ScrumMetricsService.Uses(BurndownService, "Agrega datos de burndown");
            ScrumMetricsService.Uses(VelocityService, "Agrega datos de velocidad");
            ScrumMetricsService.Uses(SprintMetricsService, "Agrega métricas de sprint");

            // Relaciones con la Base de Datos
            ProductBacklogRepository.Uses(centralDatabase, "Lee/escribe en Product Backlog", "JDBC");
            SprintBacklogRepository.Uses(centralDatabase, "Lee/escribe en Sprint Backlog", "JDBC");
            SprintRepository.Uses(centralDatabase, "Lee/escribe en Sprints", "JDBC");
            IncrementRepository.Uses(centralDatabase, "Lee/escribe en Incrementos", "JDBC");
            RetrospectiveRepository.Uses(centralDatabase, "Lee/escribe en Retrospectivas", "JDBC");
            MetricsRepository.Uses(centralDatabase, "Lee/escribe en Métricas", "JDBC");
            ImpedimentRepository.Uses(centralDatabase, "Lee/escribe en Impedimentos", "JDBC");
            CeremoniesRepository.Uses(centralDatabase, "Lee/escribe en Ceremonias", "JDBC");
            BacklogRepository.Uses(centralDatabase, "Lee/escribe en Backlog", "JDBC");

            // Relaciones con otros contenedores
            ProductBacklogService.Uses(aiService, "Usa IA para priorización y sugerencias", "HTTP/REST");
            SprintPlanningService.Uses(projectService, "Consulta información de proyectos", "HTTP/REST");
            ScrumEventsService.Uses(notificationService, "Envía notificaciones de eventos", "JMS");
            ScrumMetricsService.Uses(projectService, "Obtiene datos de proyectos para métricas", "HTTP/REST");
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

            // Estilos para Repositories
            styles.Add(new ElementStyle("Scrum Repository") { Background = "#b71c1c", Color = "#ffffff", Shape = Shape.Component });
            styles.Add(new ElementStyle("Estimation") { Background = "#8e24aa", Color = "#ffffff", Shape = Shape.Component });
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
            componentView.Add(aiService);
            componentView.Add(notificationService);
            componentView.Add(projectService);

            // Aplicar tags para estilos
            var components = scrumArtifactsService.Components;
            foreach (var component in components)
            {
                if (component.Technology == "Spring Boot Controller")
                    component.AddTags("Spring Boot Controller");
                if (component.Technology == "Spring Service")
                    component.AddTags("Spring Service");
                if (component.Technology == "Spring Data JPA")
                    component.AddTags("Scrum Repository");
            }

            EstimationService.AddTags("Estimation");
        }
    }
}