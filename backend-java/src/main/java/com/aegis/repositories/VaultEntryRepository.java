package com.aegis.repositories;

import com.aegis.models.VaultEntry;
import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.data.jpa.repository.Query;
import org.springframework.data.repository.query.Param;
import org.springframework.stereotype.Repository;

import java.util.List;
import java.util.Optional;

@Repository
public interface VaultEntryRepository extends JpaRepository<VaultEntry, Long> {
    List<VaultEntry> findByUserId(Long userId);

    @Query("SELECT v FROM VaultEntry v JOIN FETCH v.user WHERE v.user.id = :userId")
    List<VaultEntry> findByUserIdWithUser(@Param("userId") Long userId);

    @Query("SELECT v FROM VaultEntry v JOIN FETCH v.user WHERE v.id = :id")
    Optional<VaultEntry> findByIdWithUser(@Param("id") Long id);
}
