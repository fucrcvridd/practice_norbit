INSERT INTO public.attributes (name, bonus_damage, is_universal) VALUES
    ('Strength', 1.00, FALSE),
    ('Agility', 1.00, FALSE),
    ('Intelligence', 1.00, FALSE),
    ('Universal', 0.70, TRUE);

INSERT INTO public.roles (name, farm_priority, is_core_role) VALUES
    ('Carry', 1.0, TRUE),
    ('Mid', 2.0, TRUE),
    ('Offlane', 3.0, TRUE),
    ('Support', 5.0, FALSE),
    ('Initiator', 3.5, FALSE);

INSERT INTO public.heroes (localized_name, internal_name, base_move_speed, win_rate_percent, is_melee, released_at, attribute_id) VALUES
    ('Pudge', 'npc_dota_hero_pudge', 280.0, 51.20, TRUE, '2011-08-01T00:00:00Z', 1),
    ('Anti-Mage', 'npc_dota_hero_antimage', 310.0, 49.85, TRUE, '2011-08-01T00:00:00Z', 2),
    ('Crystal Maiden', 'npc_dota_hero_crystal_maiden', 280.0, 52.40, FALSE, '2011-08-01T00:00:00Z', 3),
    ('Invoker', 'npc_dota_hero_invoker', 285.0, 48.90, FALSE, '2012-01-19T00:00:00Z', 4),
    ('Axe', 'npc_dota_hero_axe', 315.0, 53.10, TRUE, '2011-08-01T00:00:00Z', 1);

INSERT INTO public.hero_roles (hero_id, role_id, suitability_rating, is_primary_role) VALUES
    (1, 3, 7.5, TRUE),
    (1, 4, 8.0, FALSE),
    (1, 5, 8.5, FALSE),
    (2, 1, 9.5, TRUE),
    (3, 4, 9.5, TRUE),
    (4, 2, 9.0, TRUE),
    (5, 3, 9.0, TRUE),
    (5, 5, 9.5, FALSE);

INSERT INTO public.match_stats (hero_id, patch_version, duration_minutes, is_win, played_at) VALUES
    (1, '7.37', 38.50, TRUE,  NOW() - INTERVAL '20 days'),
    (1, '7.37', 44.20, FALSE, NOW() - INTERVAL '10 days'),
    (2, '7.37', 41.00, TRUE,  NOW() - INTERVAL '5 days'),
    (3, '7.36', 32.75, TRUE,  NOW() - INTERVAL '3 years'),
    (5, '7.37', 29.40, TRUE,  NOW() - INTERVAL '2 days');