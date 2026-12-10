CREATE EXTENSION IF NOT EXISTS pgcrypto;

CREATE TABLE public.attributes (
    attribute_id       INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    external_id        UUID NOT NULL DEFAULT gen_random_uuid(),
    name               VARCHAR(40) NOT NULL,
    bonus_damage       NUMERIC(4, 2) NOT NULL,
    is_universal       BOOLEAN NOT NULL DEFAULT FALSE,
    created_at         TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE public.roles (
    role_id            INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    external_id        UUID NOT NULL DEFAULT gen_random_uuid(),
    name               VARCHAR(50) NOT NULL,
    farm_priority      NUMERIC(3, 1) NOT NULL,
    is_core_role       BOOLEAN NOT NULL DEFAULT FALSE,
    created_at         TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE public.heroes (
    hero_id            INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    external_id        UUID NOT NULL DEFAULT gen_random_uuid(),
    localized_name     VARCHAR(80) NOT NULL,
    internal_name      VARCHAR(100) NOT NULL,
    base_move_speed    NUMERIC(5, 1) NOT NULL,
    win_rate_percent   NUMERIC(5, 2) NOT NULL,
    is_melee           BOOLEAN NOT NULL DEFAULT TRUE,
    released_at        TIMESTAMPTZ NULL,
    attribute_id       INT NOT NULL,
    created_at         TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    CONSTRAINT fk_heroes_attributes
        FOREIGN KEY (attribute_id) REFERENCES public.attributes (attribute_id)
);

CREATE UNIQUE INDEX ux_heroes_internal_name
ON public.heroes (internal_name);

CREATE TABLE public.hero_roles (
    hero_id            INT NOT NULL,
    role_id            INT NOT NULL,
    suitability_rating NUMERIC(3, 1) NOT NULL DEFAULT 5.0,
    is_primary_role    BOOLEAN NOT NULL DEFAULT FALSE,
    updated_at         TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    CONSTRAINT pk_hero_roles PRIMARY KEY (hero_id, role_id),
    CONSTRAINT fk_hero_roles_heroes
        FOREIGN KEY (hero_id) REFERENCES public.heroes (hero_id) ON DELETE CASCADE,
    CONSTRAINT fk_hero_roles_roles
        FOREIGN KEY (role_id) REFERENCES public.roles (role_id) ON DELETE CASCADE
);

CREATE TABLE public.match_stats (
    match_stat_id      INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    external_id        UUID NOT NULL DEFAULT gen_random_uuid(),
    hero_id            INT NOT NULL,
    patch_version      VARCHAR(20) NOT NULL,
    duration_minutes   NUMERIC(5, 2) NOT NULL,
    is_win             BOOLEAN NOT NULL,
    played_at          TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    CONSTRAINT fk_match_stats_heroes
        FOREIGN KEY (hero_id) REFERENCES public.heroes (hero_id) ON DELETE CASCADE
);