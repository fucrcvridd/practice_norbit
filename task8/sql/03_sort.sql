--1
SELECT hero_id, external_id, localized_name, internal_name, base_move_speed, win_rate_percent, is_melee
FROM public.heroes
WHERE is_melee = TRUE
  AND win_rate_percent >= 50.00
ORDER BY win_rate_percent DESC, localized_name ASC;

--2
BEGIN;

UPDATE public.heroes
SET base_move_speed = base_move_speed + 5.0
WHERE internal_name = 'npc_dota_hero_antimage';

DELETE FROM public.match_stats
WHERE played_at < NOW() - INTERVAL '2 years';

COMMIT;

--3
SELECT
    a.name AS attribute_name,
    COUNT(h.hero_id) AS heroes_count,
    ROUND(AVG(h.win_rate_percent), 2) AS avg_win_rate,
    COUNT(*) FILTER (WHERE h.is_melee) AS melee_count
FROM public.attributes AS a
LEFT JOIN public.heroes AS h ON h.attribute_id = a.attribute_id
GROUP BY a.attribute_id, a.name
HAVING COUNT(h.hero_id) >= 1
ORDER BY heroes_count DESC, avg_win_rate DESC;

--4.1
SELECT h.localized_name, m.match_stat_id, m.patch_version, m.duration_minutes, m.is_win
FROM public.heroes AS h
LEFT JOIN public.match_stats AS m ON m.hero_id = h.hero_id
ORDER BY h.localized_name, m.played_at;
--4.2
SELECT h.localized_name, m.match_stat_id, m.patch_version, m.duration_minutes, m.is_win
FROM public.heroes AS h
RIGHT JOIN public.match_stats AS m ON m.hero_id = h.hero_id
ORDER BY m.played_at DESC;
--4.3
SELECT h.localized_name, r.name AS role_name, hr.suitability_rating, hr.is_primary_role
FROM public.heroes AS h
INNER JOIN public.hero_roles AS hr ON hr.hero_id = h.hero_id
INNER JOIN public.roles AS r ON r.role_id = hr.role_id
ORDER BY h.localized_name, hr.is_primary_role DESC;